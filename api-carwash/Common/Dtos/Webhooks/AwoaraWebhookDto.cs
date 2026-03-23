namespace CarWash.Api.Common.Dtos.Webhooks;

/// <summary>
/// DTO que representa un evento recibido desde el Webhook de AWOARA.
/// </summary>
public class AwoaraWebhookDto
{
    /// <summary>Tipo de evento enviado por la máquina (ej: payment.success, payment.failed).</summary>
    /// <example>payment.success</example>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Identificador único de la transacción en la máquina AWOARA.</summary>
    /// <example>TX-998877</example>
    public string TransactionId { get; set; } = string.Empty;

    /// <summary>Identificador de la máquina física donde ocurrió el evento.</summary>
    /// <example>MACH-CAR-01</example>
    public string MachineId { get; set; } = string.Empty;

    /// <summary>Monto total de la transacción.</summary>
    /// <example>150.00</example>
    public decimal Amount { get; set; }

    /// <summary>Moneda del pago.</summary>
    /// <example>HNL</example>
    public string Currency { get; set; } = "HNL";

    /// <summary>ID del programa de lavado asociado.</summary>
    /// <example>PRG-01</example>
    public string WashProgramId { get; set; } = string.Empty;

    /// <summary>Nombre del programa de lavado seleccionado.</summary>
    /// <example>Lavado Full</example>
    public string WashProgramName { get; set; } = string.Empty;

    /// <summary>Método de pago utilizado (NFC, Cash, Card).</summary>
    /// <example>NFC</example>
    public string PaymentMethod { get; set; } = "NFC";

    /// <summary>Correo electrónico del cliente (proporcionado en la máquina).</summary>
    /// <example>cliente@correo.com</example>
    public string? CustomerEmail { get; set; }

    /// <summary>Número telefónico del cliente.</summary>
    public string? CustomerPhone { get; set; }

    /// <summary>Nombre del cliente para la factura personalizada.</summary>
    /// <example>Consumidor Final</example>
    public string? CustomerName { get; set; }

    /// <summary>Canal de entrega para la factura electrónica (Email, WhatsApp, Print).</summary>
    /// <example>Print</example>
    public string DeliveryChannel { get; set; } = "Print";

    /// <summary>Fecha y hora en que ocurrió el evento (según la máquina).</summary>
    public DateTime Timestamp { get; set; }

    /// <summary>Razón del fallo en caso de que EventType sea payment.failed.</summary>
    public string? FailureReason { get; set; }
}

/// <summary>
/// Respuesta estandarizada del servidor tras recibir un Webhook.
/// </summary>
public class WebhookResponseDto
{
    /// <summary>Indica si el evento fue recibido y procesado correctamente por el middleware.</summary>
    /// <example>true</example>
    public bool Received { get; set; }

    /// <summary>Mensaje descriptivo del resultado del procesamiento.</summary>
    /// <example>Evento procesado exitosamente y cola de facturación activada.</example>
    public string Message { get; set; } = string.Empty;

    /// <summary>ID de la transacción que fue procesada.</summary>
    /// <example>TX-998877</example>
    public string? TransactionId { get; set; }
}
