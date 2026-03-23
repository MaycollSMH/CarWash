namespace CarWash.Api.Data.QueryModels;

/// <summary>
/// Represents a summary row returned by raw SQL queries for transaction reporting.
/// </summary>
public class TransactionSummaryRow
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal TotalAmount { get; set; }
}
