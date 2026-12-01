using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Clientes;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Entities.Cartera;

/// <summary>
/// Cuenta por cobrar (factura, honorario o cargo) de un cliente. Es la base de los recordatorios de saldo vencido.
/// Moneda, monto, saldo y estado solo cambian por los métodos de dominio (registro, abonos, anulación).
/// Índices: único (ClienteId, Tipo, Serie, Numero); (Estado, FechaVencimiento); CodigoExterno.
/// Las fechas son locales de la empresa: el "hoy" que reciben los métodos se calcula con Empresa.ZonaHoraria.
/// </summary>
public class DocumentoCobro : EntidadBase
{
    public int ClienteId { get; set; }
    public TipoDocumentoCobro Tipo { get; set; } = TipoDocumentoCobro.Factura;
    [MaxLength(20)] public string? Serie { get; set; }
    [Required, MaxLength(40)] public string Numero { get; set; } = string.Empty;
    [MaxLength(250)] public string? Concepto { get; set; }

    public DateOnly FechaEmision { get; set; }
    public DateOnly FechaVencimiento { get; set; }

    /// <summary>ISO 4217. Cada documento lleva su propia moneda (un mismo cliente puede deber en GTQ y en USD).</summary>
    [Required, MaxLength(3)] public string Moneda { get; private set; } = string.Empty;
    public decimal MontoOriginal { get; private set; }
    public decimal Saldo { get; private set; }
    public EstadoDocumentoCobro Estado { get; private set; } = EstadoDocumentoCobro.Pendiente;

    public OrigenRegistro Origen { get; set; } = OrigenRegistro.Manual;
    /// <summary>Id del documento en el sistema del cliente (ERP, Excel). Permite reimportar sin duplicar.</summary>
    [MaxLength(60)] public string? CodigoExterno { get; set; }

    public DateTime? AnuladoEn { get; private set; }
    public int? AnuladoPorId { get; private set; }
    [MaxLength(300)] public string? MotivoAnulacion { get; private set; }

    /// <summary>Concurrencia optimista: dos abonos simultáneos no pueden dejar el saldo inconsistente. En PostgreSQL se mapea a xmin.</summary>
    [Timestamp] public uint Version { get; set; }

    public Cliente? Cliente { get; set; }
    public ICollection<PagoAplicacion> Aplicaciones { get; set; } = [];

    /// <summary>Para EF Core. En código usar <see cref="Registrar"/>.</summary>
    protected DocumentoCobro() { }

    public static DocumentoCobro Registrar(
        int clienteId,
        string numero,
        DateOnly fechaEmision,
        DateOnly fechaVencimiento,
        string moneda,
        decimal monto,
        TipoDocumentoCobro tipo = TipoDocumentoCobro.Factura,
        OrigenRegistro origen = OrigenRegistro.Manual)
    {
        if (string.IsNullOrWhiteSpace(numero))
        {
            throw new ReglaNegocioException("El número de documento es obligatorio.");
        }

        if (fechaVencimiento < fechaEmision)
        {
            throw new ReglaNegocioException("La fecha de vencimiento no puede ser anterior a la de emisión.");
        }

        Montos.ValidarPositivo(monto, "El monto del documento");

        return new DocumentoCobro
        {
            ClienteId = clienteId,
            Tipo = tipo,
            Numero = numero.Trim(),
            FechaEmision = fechaEmision,
            FechaVencimiento = fechaVencimiento,
            Moneda = CodigosIso.NormalizarMoneda(moneda),
            MontoOriginal = monto,
            Saldo = monto,
            Origen = origen,
        };
    }

    public bool TieneSaldo => Estado is EstadoDocumentoCobro.Pendiente or EstadoDocumentoCobro.Parcial;

    /// <summary>Vencido desde el día siguiente a FechaVencimiento (el día del vencimiento todavía está al día).</summary>
    public bool EstaVencido(DateOnly hoy) => TieneSaldo && hoy > FechaVencimiento;

    public int DiasVencido(DateOnly hoy) => EstaVencido(hoy) ? hoy.DayNumber - FechaVencimiento.DayNumber : 0;

    /// <summary>Negativo = faltan días; 0 = vence hoy; positivo = días de atraso. Lo usan los pasos de recordatorio.</summary>
    public int DiasRespectoVencimiento(DateOnly hoy) => hoy.DayNumber - FechaVencimiento.DayNumber;

    /// <summary>Tramo para el reporte de antigüedad de saldos.</summary>
    public RangoAntiguedad Antiguedad(DateOnly hoy) => DiasVencido(hoy) switch
    {
        0 => RangoAntiguedad.AlDia,
        <= 30 => RangoAntiguedad.De1a30,
        <= 60 => RangoAntiguedad.De31a60,
        <= 90 => RangoAntiguedad.De61a90,
        _ => RangoAntiguedad.MasDe90,
    };

    /// <summary>Solo se llama desde <see cref="Pago.AplicarA"/>, que valida cliente y moneda.</summary>
    internal void AplicarAbono(decimal monto)
    {
        if (!TieneSaldo)
        {
            throw new ReglaNegocioException($"El documento {Numero} no tiene saldo pendiente ({Estado}).");
        }

        Montos.ValidarPositivo(monto, "El abono");
        if (monto > Saldo)
        {
            throw new ReglaNegocioException($"El abono ({monto:N2}) supera el saldo del documento {Numero} ({Saldo:N2}).");
        }

        Saldo -= monto;
        Estado = Saldo == 0 ? EstadoDocumentoCobro.Pagado : EstadoDocumentoCobro.Parcial;
    }

    /// <summary>Solo se llama desde <see cref="Pago.Anular"/>.</summary>
    internal void RevertirAbono(decimal monto)
    {
        if (Estado == EstadoDocumentoCobro.Anulado)
        {
            throw new ReglaNegocioException($"El documento {Numero} está anulado.");
        }

        if (monto <= 0 || Saldo + monto > MontoOriginal)
        {
            throw new ReglaNegocioException($"La reversión dejaría el saldo del documento {Numero} por encima de su monto original.");
        }

        Saldo += monto;
        Estado = Saldo == MontoOriginal ? EstadoDocumentoCobro.Pendiente : EstadoDocumentoCobro.Parcial;
    }

    /// <summary>Solo documentos sin abonos: si tiene pagos aplicados, primero se anulan los pagos.</summary>
    public void Anular(string motivo, int? usuarioId, DateTime ahoraUtc)
    {
        if (Estado == EstadoDocumentoCobro.Anulado)
        {
            throw new ReglaNegocioException($"El documento {Numero} ya está anulado.");
        }

        if (Saldo != MontoOriginal)
        {
            throw new ReglaNegocioException($"El documento {Numero} tiene abonos aplicados: anulá primero los pagos.");
        }

        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new ReglaNegocioException("El motivo de anulación es obligatorio.");
        }

        Estado = EstadoDocumentoCobro.Anulado;
        Saldo = 0;
        AnuladoEn = ahoraUtc;
        AnuladoPorId = usuarioId;
        MotivoAnulacion = motivo.Trim();
    }
}

internal static class Montos
{
    /// <summary>Mayor que cero y con máximo dos decimales (evita saldos de 0.001 que nunca se cierran).</summary>
    public static void ValidarPositivo(decimal monto, string nombre)
    {
        if (monto <= 0)
        {
            throw new ReglaNegocioException($"{nombre} debe ser mayor que cero.");
        }

        if (decimal.Round(monto, 2) != monto)
        {
            throw new ReglaNegocioException($"{nombre} admite como máximo dos decimales.");
        }
    }
}
