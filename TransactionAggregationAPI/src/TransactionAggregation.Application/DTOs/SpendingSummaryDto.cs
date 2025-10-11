namespace TransactionAggregation.Application.DTOs;

/// <summary>
/// Spending summary for a customer over a period
/// </summary>
public sealed class SpendingSummaryDto
{
    public string CustomerId { get; init; } = string.Empty;
    public DateTime PeriodStart { get; init; }
    public DateTime PeriodEnd { get; init; }
    public int TotalTransactions { get; init; }
    public decimal TotalDebits { get; init; }
    public decimal TotalCredits { get; init; }
    public decimal NetAmount { get; init; }
    public decimal AverageTransaction { get; init; }
    public List<CategorySummaryDto> Categories { get; init; } = new();
    public Dictionary<string, decimal> BySource { get; init; } = new();
}

public sealed class CategorySummaryDto
{
    public string Category { get; init; } = string.Empty;
    public int TransactionCount { get; init; }
    public decimal TotalAmount { get; init; }
    public decimal Percentage { get; init; }
    public decimal AverageAmount { get; init; }
}