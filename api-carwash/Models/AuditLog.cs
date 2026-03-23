using System.ComponentModel.DataAnnotations.Schema;

namespace CarWash.Api.Models;

[Table("RegistrosAuditoria")]
public class AuditLog
{
    [Column("Id")]
    public int Id { get; set; }

    /// <summary>WebhookRecibido, FacturaGenerada, FacturaFallida, PagoFallido, FirmaInvalida</summary>
    [Column("TipoEvento")]
    public string EventType { get; set; } = string.Empty;

    [Column("IdTransaccion")]
    public string? TransactionId { get; set; }

    [Column("IdFactura")]
    public string? InvoiceId { get; set; }

    [Column("Detalles")]
    public string? Details { get; set; }

    /// <summary>Informacion, Advertencia, Error</summary>
    [Column("Nivel")]
    public string Level { get; set; } = "Informacion";

    [Column("OcurridoEn")]
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
