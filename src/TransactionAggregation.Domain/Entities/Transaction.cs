using Ardalis.GuardClauses;
using TransactionAggregation.Domain.Enums;

namespace TransactionAggregation.Domain.Entities;

/// <summary>
/// Represents a financial transaction
/// Domain Entity following DDD principles
/// EF Core compatible with private setters
/// </summary>
public sealed class Transaction
{
    public string TransactionId { get; private set; }
    public string CustomerId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; }
    public TransactionType TransactionType { get; private set; }
    public TransactionCategory Category { get; private set; }
    public string? MerchantName { get; private set; }
    public string? MerchantCode { get; private set; }
    public string Description { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public DateTime PostingDate { get; private set; }
    public DataSource DataSource { get; private set; }
    public decimal? BalanceAfter { get; private set; }
    public string? ReferenceNumber { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // EF Core requires a parameterless constructor (can be private)
    private Transaction()
    {
        TransactionId = string.Empty;
        CustomerId = string.Empty;
        Currency = "ZAR";
        Description = string.Empty;
    }

    public Transaction(
        string transactionId,
        string customerId,
        decimal amount,
        string currency,
        TransactionType transactionType,
        string description,
        DateTime transactionDate,
        DateTime postingDate,
        DataSource dataSource,
        TransactionCategory category = TransactionCategory.Uncategorized,
        string? merchantName = null,
        string? merchantCode = null,
        decimal? balanceAfter = null,
        string? referenceNumber = null)
    {
        TransactionId = Guard.Against.NullOrWhiteSpace(transactionId);
        CustomerId = Guard.Against.NullOrWhiteSpace(customerId);
        Amount = Guard.Against.NegativeOrZero(amount);
        Currency = Guard.Against.NullOrWhiteSpace(currency);
        Description = Guard.Against.NullOrWhiteSpace(description);

        TransactionType = transactionType;
        TransactionDate = transactionDate;
        PostingDate = postingDate;
        DataSource = dataSource;
        Category = category;
        MerchantName = merchantName;
        MerchantCode = merchantCode;
        BalanceAfter = balanceAfter;
        ReferenceNumber = referenceNumber;

        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateCategory(TransactionCategory category)
    {
        Category = category;
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal GetSignedAmount()
    {
        return TransactionType == TransactionType.Debit ? -Amount : Amount;
    }

    public bool IsPotentialDuplicateOf(Transaction other)
    {
        if (other == null || TransactionId == other.TransactionId) return false;
        if (CustomerId != other.CustomerId) return false;

        var timeDiff = Math.Abs((TransactionDate - other.TransactionDate).TotalMinutes);

        return Amount == other.Amount &&
               Currency == other.Currency &&
               TransactionType == other.TransactionType &&
               timeDiff < 1 &&
               (MerchantName == other.MerchantName || Description == other.Description);
    }
}