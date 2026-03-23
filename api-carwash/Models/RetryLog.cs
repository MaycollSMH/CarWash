using System.ComponentModel.DataAnnotations.Schema;

namespace CarWash.Api.Models;

[Table("RegistrosReintentos")]
public class RetryLog
{
    [Column("Id")]
    public int Id { get; set; }

    [Column("IdFactura")]
    public int InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }

    [Column("NumeroIntento")]
    public int AttemptNumber { get; set; }

    [Column("CargaSolicitud")]
    public string? RequestPayload { get; set; }

    [Column("CuerpoRespuesta")]
    public string? ResponseBody { get; set; }

    [Column("CodigoEstadoHttp")]
    public int? HttpStatusCode { get; set; }

    [Column("Exitoso")]
    public bool Success { get; set; }

    [Column("MensajeError")]
    public string? ErrorMessage { get; set; }

    [Column("IntentadoEn")]
    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
}
