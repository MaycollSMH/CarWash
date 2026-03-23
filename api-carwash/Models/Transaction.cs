using System.ComponentModel.DataAnnotations.Schema;

namespace CarWash.Api.Models;

[Table("Transacciones")]
public class Transaction
{
    [Column("Id")]
    public int Id { get; set; }

    [Column("IdTransaccionAwoara")]
    public string AwoaraTransactionId { get; set; } = string.Empty;

    [Column("IdMaquina")]
    public string MachineId { get; set; } = string.Empty;

    [Column("IdProgramaLavado")]
    public string WashProgramId { get; set; } = string.Empty;

    [Column("NombreProgramaLavado")]
    public string WashProgramName { get; set; } = string.Empty;

    [Column("Monto")]
    public decimal Amount { get; set; }

    [Column("MontoImpuesto")]
    public decimal TaxAmount { get; set; }

    [Column("MontoTotal")]
    public decimal TotalAmount { get; set; }

    [Column("Moneda")]
    public string Currency { get; set; } = "HNL";

    [Column("MetodoPago")]
    public string PaymentMethod { get; set; } = "NFC";

    /// <summary>Pendiente, Facturado, Fallido</summary>
    [Column("Estado")]
    public string Status { get; set; } = "Pendiente";

    [Column("CorreoCliente")]
    public string? CustomerEmail { get; set; }

    [Column("TelefonoCliente")]
    public string? CustomerPhone { get; set; }

    [Column("NombreCliente")]
    public string? CustomerName { get; set; }

    /// <summary>Correo, WhatsApp, Impresion</summary>
    [Column("CanalEntrega")]
    public string DeliveryChannel { get; set; } = "Impresion";

    [Column("FechaTransaccion")]
    public DateTime TransactionDate { get; set; }

    [Column("CreadoEn")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("IdFactura")]
    public int? InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }

    [Column("IdEventoWebhook")]
    public int WebhookEventId { get; set; }
    public WebhookEvent? WebhookEvent { get; set; }
}
