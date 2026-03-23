namespace CarWash.Api.Common.Dtos.Invoices;

/// <summary>
/// DTO para la solicitud de creación de factura en Yalo Cobro.
/// </summary>
public class CreateYaloCobroInvoiceDto
{
    /// <summary>Número de orden o referencia de la transacción.</summary>
    /// <example>ORD-789456</example>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>Nombre o Razón Social del cliente.</summary>
    /// <example>Consumidor Final</example>
    public string CustomerName { get; set; } = "Cliente General";

    /// <summary>Dirección de correo electrónico para envío de factura.</summary>
    /// <example>cliente@correo.com</example>
    public string? CustomerEmail { get; set; }

    /// <summary>Número telefónico del cliente.</summary>
    public string? CustomerPhone { get; set; }

    /// <summary>Lista de ítems o servicios a facturar.</summary>
    public List<InvoiceLineItemDto> Items { get; set; } = new();

    /// <summary>Tasa de impuesto aplicada (ej: 0.15).</summary>
    /// <example>0.15</example>
    public decimal TaxRate { get; set; }

    /// <summary>Moneda de la factura.</summary>
    /// <example>HNL</example>
    public string Currency { get; set; } = "HNL";

    /// <summary>Canal de entrega: Email, WhatsApp, Print.</summary>
    /// <example>Print</example>
    public string DeliveryChannel { get; set; } = "Print";

    /// <summary>Dirección física opcional.</summary>
    public string? DeliveryAddress { get; set; }
}

/// <summary>Detalle de una línea de factura.</summary>
public class InvoiceLineItemDto
{
    /// <summary>Descripción resumida del servicio.</summary>
    /// <example>Lavado Full</example>
    public string Description { get; set; } = string.Empty;

    /// <summary>Cantidad de unidades.</summary>
    /// <example>1</example>
    public int Quantity { get; set; } = 1;

    /// <summary>Precio por unidad (sin impuestos).</summary>
    /// <example>130.43</example>
    public decimal UnitPrice { get; set; }

    /// <summary>Total de la línea de factura.</summary>
    /// <example>130.43</example>
    public decimal Total { get; set; }
}

/// <summary>Respuesta obtenida tras intentar generar una factura en Yalo Cobro.</summary>
public class YaloCobroInvoiceResponseDto
{
    /// <summary>ID de la factura generada en Yalo Cobro.</summary>
    /// <example>INV-YALO-001</example>
    public string InvoiceId { get; set; } = string.Empty;

    /// <summary>Estado devuelto por el proveedor de facturación.</summary>
    /// <example>Generated</example>
    public string Status { get; set; } = string.Empty;

    /// <summary>URL pública para previsualizar la factura.</summary>
    public string? InvoiceUrl { get; set; }

    /// <summary>Fecha y hora de generación exitosa.</summary>
    public DateTime GeneratedAt { get; set; }
}

/// <summary>Información integral de una factura en nuestra base de datos.</summary>
public class InvoiceDto
{
    /// <summary>Identificador interno correlativo.</summary>
    /// <example>10</example>
    public int Id { get; set; }

    /// <summary>Identificador oficial en el sistema externo.</summary>
    /// <example>FE-998877</example>
    public string YaloCobroInvoiceId { get; set; } = string.Empty;

    /// <summary>Número de orden vinculado.</summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>ID de transacción de AWOARA origen.</summary>
    public string AwoaraTransactionId { get; set; } = string.Empty;

    /// <summary>Nombre del cliente facturado.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Email de contacto del cliente.</summary>
    public string? CustomerEmail { get; set; }

    /// <summary>Monto neto (sin impuestos).</summary>
    public decimal Subtotal { get; set; }

    /// <summary>Total de impuestos (ISV).</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Total bruto pagado (Subtotal + ISV).</summary>
    public decimal Total { get; set; }

    /// <summary>Moneda utilizada.</summary>
    /// <example>HNL</example>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Estado local (Pending, Generated, Failed).</summary>
    /// <example>Generated</example>
    public string Status { get; set; } = string.Empty;

    /// <summary>Medio de entrega configurado.</summary>
    public string DeliveryChannel { get; set; } = string.Empty;

    /// <summary>Intentos fallidos de generación.</summary>
    public int RetryCount { get; set; }

    /// <summary>Fecha de registro de la solicitud.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Fecha efectiva de generación en Yalo.</summary>
    public DateTime? GeneratedAt { get; set; }

    /// <summary>Fecha de envío confirmada (si aplica).</summary>
    public DateTime? SentAt { get; set; }
}
