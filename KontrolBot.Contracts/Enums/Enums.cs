namespace KontrolBot.Contracts.Enums;

public enum PlanSuscripcion { Basico, Profesional, Empresarial }
public enum EstadoEmpresa { Activa, Suspendida, Vencida }
public enum ProveedorMensajeria { MetaCloudApi, Twilio, Otro }

public enum ModuloSistema { Dashboard, Empresas, Usuarios, Roles, Chatbots, Conversaciones, Clientes, Tickets, Campanas, Reportes, Configuracion, Auditoria, Cartera }
public enum AccionPermiso { Ver, Crear, Editar, Eliminar, Exportar }

public enum EstadoConversacion { Bot, EsperandoAgente, Agente, Cerrada }
public enum DireccionMensaje { Entrante, Saliente }
public enum RemitenteTipo { Cliente, Bot, Agente, Sistema }
public enum TipoMensaje { Texto, Imagen, Documento, Audio, Video, Ubicacion, Contacto, Plantilla, Interactivo }
public enum EstadoEntrega { Pendiente, Enviado, Entregado, Leido, Fallido }

public enum EstadoTicket { Nuevo, Asignado, EnSeguimiento, Cerrado }
public enum PrioridadTicket { Baja, Media, Alta, Urgente }

public enum CategoriaPlantilla { Utilidad, Marketing, Autenticacion }
public enum EstadoPlantilla { Borrador, Pendiente, Aprobada, Rechazada }
public enum TipoCampana { RecordatorioVencimiento, Cobro, OfertaServicio, Informativa, AvisoRegulatorio }
public enum EstadoCampana { Borrador, Programada, Enviando, Completada, Cancelada }

public enum AlcanceMeta { Empresa, Equipo, Agente }
public enum TipoMetrica { ConversacionesAtendidas, TiempoPrimeraRespuestaMin, TicketsCerrados, VentasCerradas, MontoVentas, PorcentajeResueltoPorBot }

public enum ResultadoAuditoria { Exitoso, Denegado, Fallido }

public enum EstadoEventoWebhook { Pendiente, Procesado, Descartado, Fallido }

// Cartera (cuentas por cobrar)
public enum TipoDocumentoCobro { Factura, Servicio, NotaDebito, Otro }
public enum EstadoDocumentoCobro { Pendiente, Parcial, Pagado, Anulado }
public enum OrigenRegistro { Manual, Importacion, Integracion }
public enum MetodoPago { Efectivo, Transferencia, Deposito, Tarjeta, Cheque, Otro }
public enum EstadoPago { Registrado, Anulado }
public enum EstadoPromesaPago { Vigente, Cumplida, Incumplida, Cancelada }
public enum CanalGestion { WhatsApp, Llamada, Correo, Visita, Nota }
public enum ResultadoGestion { Contactado, NoContesta, PromesaPago, Reclamo, DatosIncorrectos, Otro }
public enum RangoAntiguedad { AlDia, De1a30, De31a60, De61a90, MasDe90 }
