namespace CarWash.Api.Common.Dtos.Transactions;

/// <summary>
/// Información detallada de una transacción.
/// </summary>
public class TransactionDto
{
    /// <summary>
    /// ID interno de la transacción.
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// ID único de transacción originado en AWOARA.
    /// </summary>
    /// <example>TX-AWO-001</example>
    public string AwoaraTransactionId { get; set; } = string.Empty;

    /// <summary>
    /// Identificador de la máquina de lavado.
    /// </summary>
    /// <example>MACH-01</example>
    public string MachineId { get; set; } = string.Empty;

    /// <summary>
    /// Código del programa de lavado seleccionado.
    /// </summary>
    /// <example>PRG-01</example>
    public string WashProgramId { get; set; } = string.Empty;

    /// <summary>
    /// Nombre comercial del programa seleccionado.
    /// </summary>
    /// <example>Lavado Completo</example>
    public string WashProgramName { get; set; } = string.Empty;

    /// <summary>
    /// Subtotal de la transacción.
    /// </summary>
    /// <example>130.43</example>
    public decimal Amount { get; set; }

    /// <summary>
    /// Monto del impuesto (ISV 15%).
    /// </summary>
    /// <example>19.57</example>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// Monto total pagado.
    /// </summary>
    /// <example>150.00</example>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Moneda del pago (ej: HNL).
    /// </summary>
    /// <example>HNL</example>
    public string Currency { get; set; } = string.Empty;

    /// <summary>
    /// Estado de la transacción (Success, Failed).
    /// </summary>
    /// <example>Success</example>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del cliente para la factura.
    /// </summary>
    /// <example>Juan Perez</example>
    public string? CustomerName { get; set; }

    /// <summary>
    /// Canal por el cual se enviará/entregará la factura.
    /// </summary>
    /// <example>Email</example>
    public string DeliveryChannel { get; set; } = string.Empty;

    /// <summary>
    /// Fecha original de la transacción en la máquina.
    /// </summary>
    public DateTime TransactionDate { get; set; }

    /// <summary>
    /// Fecha en que se registró la transacción en el middleware.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Resumen de la factura asociada si existe.
    /// </summary>
    public InvoiceSummaryDto? Invoice { get; set; }
}

/// <summary>
/// Resumen de la información de facturación asociada a una transacción.
/// </summary>
public class InvoiceSummaryDto
{
    /// <summary>
    /// ID interno de la factura.
    /// </summary>
    /// <example>50</example>
    public int Id { get; set; }

    /// <summary>
    /// Identificador oficial de la factura en Yalo Cobro.
    /// </summary>
    /// <example>FE-YALO-789</example>
    public string YaloCobroInvoiceId { get; set; } = string.Empty;

    /// <summary>
    /// Estado de la facturación en Yalo Cobro.
    /// </summary>
    /// <example>Success</example>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Fecha y hora en que se generó la factura.
    /// </summary>
    public DateTime? GeneratedAt { get; set; }
}

/// <summary>
/// Filtros aplicables al listado de transacciones.
/// </summary>
public class TransactionFilterDto
{
    /// <summary>
    /// Filtrar por estado específico.
    /// </summary>
    /// <example>Success</example>
    public string? Status { get; set; }

    /// <summary>
    /// Filtrar por una máquina específica.
    /// </summary>
    /// <example>MACH-01</example>
    public string? MachineId { get; set; }

    /// <summary>
    /// Fecha mínima de inicio para el filtro.
    /// </summary>
    public DateTime? From { get; set; }

    /// <summary>
    /// Fecha máxima de fin para el filtro.
    /// </summary>
    public DateTime? To { get; set; }

    /// <summary>
    /// Número de página a retornar.
    /// </summary>
    /// <example>1</example>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Cantidad de registros por página.
    /// </summary>
    /// <example>20</example>
    public int PageSize { get; set; } = 20;
}
