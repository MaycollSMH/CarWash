using System.ComponentModel.DataAnnotations.Schema;

namespace CarWash.Api.Models;

[Table("Facturas")]
public class Invoice
{
    [Column("Id")]
    public int Id { get; set; }

    [Column("IdFacturaYaloCobro")]
    public string YaloCobroInvoiceId { get; set; } = string.Empty;

    [Column("NumeroOrden")]
    public string OrderNumber { get; set; } = string.Empty;

    [Column("IdTransaccionAwoara")]
    public string AwoaraTransactionId { get; set; } = string.Empty;

    [Column("NombreCliente")]
    public string CustomerName { get; set; } = "Cliente General";

    [Column("CorreoCliente")]
    public string? CustomerEmail { get; set; }

    [Column("TelefonoCliente")]
    public string? CustomerPhone { get; set; }

    [Column("Subtotal")]
    public decimal Subtotal { get; set; }

    [Column("MontoImpuesto")]
    public decimal TaxAmount { get; set; }

    [Column("Total")]
    public decimal Total { get; set; }

    [Column("Moneda")]
    public string Currency { get; set; } = "HNL";

    /// <summary>Pendiente, Generada, Enviada, Fallida</summary>
    [Column("Estado")]
    public string Status { get; set; } = "Pendiente";

    /// <summary>Correo, WhatsApp, Impresion</summary>
    [Column("CanalEntrega")]
    public string DeliveryChannel { get; set; } = "Impresion";

    [Column("DireccionEntrega")]
    public string? DeliveryAddress { get; set; }

    [Column("ContadorReintentos")]
    public int RetryCount { get; set; }

    [Column("MensajeError")]
    public string? ErrorMessage { get; set; }

    [Column("CreadoEn")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("GeneradoEn")]
    public DateTime? GeneratedAt { get; set; }

    [Column("EnviadoEn")]
    public DateTime? SentAt { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<RetryLog> RetryLogs { get; set; } = new List<RetryLog>();
}
