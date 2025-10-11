using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;

namespace TransactionAggregation.Application.Services;

/// <summary>
/// Service for automatically categorizing transactions
/// Domain service - encapsulates business logic for categorization
/// </summary>
public interface ICategorizationService
{
    /// <summary>
    /// Categorizes a single transaction based on merchant code and description
    /// </summary>
    Task<Transaction> CategorizeTransactionAsync(
        Transaction transaction,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Categorizes multiple transactions in batch
    /// </summary>
    Task<IEnumerable<Transaction>> CategorizeTransactionsAsync(
        IEnumerable<Transaction> transactions,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines category without modifying the transaction
    /// </summary>
    TransactionCategory DetermineCategory(
        string? merchantName,
        string? merchantCode,
        string description);
}