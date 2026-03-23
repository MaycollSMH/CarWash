using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWash.Api.Models;

[Table("EventosWebhook")]
public class WebhookEvent
{
    [Column("Id")]
    public int Id { get; set; }

    [Column("CargaBruta")]
    public string RawPayload { get; set; } = string.Empty;

    [Column("TipoEvento")]
    public string EventType { get; set; } = string.Empty;

    [Column("IdTransaccion")]
    public string TransactionId { get; set; } = string.Empty;

    [Column("IdMaquina")]
    public string MachineId { get; set; } = string.Empty;

    [Column("Firma")]
    public string Signature { get; set; } = string.Empty;

    [Column("FirmaValida")]
    public bool IsSignatureValid { get; set; }

    /// <summary>Recibido, Procesado, Fallido, Descartado</summary>
    [Column("Estado")]
    public string Status { get; set; } = "Recibido";

    [Column("MensajeError")]
    public string? ErrorMessage { get; set; }

    [Column("RecibidoEn")]
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    [Column("ProcesadoEn")]
    public DateTime? ProcessedAt { get; set; }
}
