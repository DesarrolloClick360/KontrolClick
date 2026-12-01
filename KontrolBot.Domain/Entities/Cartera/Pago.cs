using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Clientes;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Entities.Cartera;

/// <summary>
/// Pago recibido de un cliente. Puede cubrir varios documentos (<see cref="PagoAplicacion"/>);
/// lo que no se aplica queda como saldo a favor del cliente.
/// Sin conversión de moneda: un pago solo se aplica a documentos de su misma moneda.
/// </summary>
public class Pago : EntidadBase
{
    public int ClienteId { get; set; }
    public DateOnly FechaPago { get; set; }
    [Required, MaxLength(3)] public string Moneda { get; private set; } = string.Empty;
    public decimal Monto { get; private set; }
    public MetodoPago Metodo { get; set; } = MetodoPago.Transferencia;
    /// <summary>Número de boleta, transferencia o cheque.</summary>
    [MaxLength(60)] public string? Referencia { get; set; }
    [MaxLength(500)] public string? Observaciones { get; set; }
    public EstadoPago Estado { get; private set; } = EstadoPago.Registrado;

    public OrigenRegistro Origen { get; set; } = OrigenRegistro.Manual;
    [MaxLength(60)] public string? CodigoExterno { get; set; }

    public DateTime? AnuladoEn { get; private set; }
    public int? AnuladoPorId { get; private set; }
    [MaxLength(300)] public string? MotivoAnulacion { get; private set; }

    /// <summary>Concurrencia optimista (xmin en PostgreSQL).</summary>
    [Timestamp] public uint Version { get; set; }

    public Cliente? Cliente { get; set; }
    public ICollection<PagoAplicacion> Aplicaciones { get; set; } = [];

    /// <summary>Para EF Core. En código usar <see cref="Registrar"/>.</summary>
    protected Pago() { }

    public static Pago Registrar(
        int clienteId,
        DateOnly fechaPago,
        string moneda,
        decimal monto,
        MetodoPago metodo,
        string? referencia = null,
        OrigenRegistro origen = OrigenRegistro.Manual)
    {
        Montos.ValidarPositivo(monto, "El monto del pago");

        return new Pago
        {
            ClienteId = clienteId,
            FechaPago = fechaPago,
            Moneda = CodigosIso.NormalizarMoneda(moneda),
            Monto = monto,
            Metodo = metodo,
            Referencia = string.IsNullOrWhiteSpace(referencia) ? null : referencia.Trim(),
            Origen = origen,
        };
    }

    public decimal MontoAplicado => Aplicaciones.Sum(a => a.Monto);

    /// <summary>Lo que queda del pago sin aplicar. Un pago anulado no tiene saldo a favor.</summary>
    public decimal SaldoAFavor => Estado == EstadoPago.Registrado ? Monto - MontoAplicado : 0;

    public PagoAplicacion AplicarA(DocumentoCobro documento, decimal monto, DateTime ahoraUtc)
    {
        if (Estado == EstadoPago.Anulado)
        {
            throw new ReglaNegocioException("No se puede aplicar un pago anulado.");
        }

        if (documento.ClienteId != ClienteId)
        {
            throw new ReglaNegocioException($"El documento {documento.Numero} pertenece a otro cliente.");
        }

        if (documento.Moneda != Moneda)
        {
            throw new ReglaNegocioException($"El documento {documento.Numero} está en {documento.Moneda} y el pago en {Moneda}.");
        }

        if (monto > SaldoAFavor)
        {
            throw new ReglaNegocioException($"El monto a aplicar ({monto:N2}) supera lo disponible del pago ({SaldoAFavor:N2}).");
        }

        documento.AplicarAbono(monto);

        var aplicacion = new PagoAplicacion
        {
            Pago = this,
            PagoId = Id,
            DocumentoCobro = documento,
            DocumentoCobroId = documento.Id,
            Monto = monto,
            AplicadoEn = ahoraUtc,
        };
        Aplicaciones.Add(aplicacion);
        return aplicacion;
    }

    /// <summary>
    /// Aplica el pago a los documentos que vencen primero (los más atrasados), hasta agotar el monto.
    /// Ignora documentos de otro cliente, otra moneda o sin saldo.
    /// </summary>
    public IReadOnlyList<PagoAplicacion> AplicarAutomaticamente(IEnumerable<DocumentoCobro> documentos, DateTime ahoraUtc)
    {
        var aplicadas = new List<PagoAplicacion>();
        var candidatos = documentos
            .Where(d => d.ClienteId == ClienteId && d.Moneda == Moneda && d.TieneSaldo)
            .OrderBy(d => d.FechaVencimiento)
            .ThenBy(d => d.FechaEmision)
            .ThenBy(d => d.Id);

        foreach (var documento in candidatos)
        {
            if (SaldoAFavor == 0)
            {
                break;
            }

            aplicadas.Add(AplicarA(documento, Math.Min(SaldoAFavor, documento.Saldo), ahoraUtc));
        }

        return aplicadas;
    }

    /// <summary>
    /// Devuelve el saldo a cada documento afectado. Las aplicaciones se conservan como historial.
    /// Requiere las aplicaciones con su DocumentoCobro cargado (Include/ThenInclude).
    /// </summary>
    public void Anular(string motivo, int? usuarioId, DateTime ahoraUtc)
    {
        if (Estado == EstadoPago.Anulado)
        {
            throw new ReglaNegocioException("El pago ya está anulado.");
        }

        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new ReglaNegocioException("El motivo de anulación es obligatorio.");
        }

        foreach (var aplicacion in Aplicaciones)
        {
            var documento = aplicacion.DocumentoCobro
                ?? throw new InvalidOperationException("Cargá los documentos de las aplicaciones antes de anular el pago.");
            documento.RevertirAbono(aplicacion.Monto);
        }

        Estado = EstadoPago.Anulado;
        AnuladoEn = ahoraUtc;
        AnuladoPorId = usuarioId;
        MotivoAnulacion = motivo.Trim();
    }
}

/// <summary>Qué parte de un pago se aplicó a qué documento. Solo se inserta.</summary>
public class PagoAplicacion
{
    public int Id { get; set; }
    public int PagoId { get; set; }
    public int DocumentoCobroId { get; set; }
    public decimal Monto { get; set; }
    public DateTime AplicadoEn { get; set; }

    public Pago? Pago { get; set; }
    public DocumentoCobro? DocumentoCobro { get; set; }
}
