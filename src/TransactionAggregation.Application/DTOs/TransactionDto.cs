namespace TransactionAggregation.Application.DTOs;

/// <summary>
/// Data Transfer Object for Transaction
/// Used for API responses - decouples domain from presentation
/// </summary>
public sealed class TransactionDto
{
    public string TransactionId { get; init; } = string.Empty;
    public string CustomerId { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "ZAR";
    public string TransactionType { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string? MerchantName { get; init; }
    public string? MerchantCode { get; init; }
    public string Description { get; init; } = string.Empty;
    public DateTime TransactionDate { get; init; }
    public DateTime PostingDate { get; init; }
    public string DataSource { get; init; } = string.Empty;
    public decimal? BalanceAfter { get; init; }
    public string? ReferenceNumber { get; init; }
}