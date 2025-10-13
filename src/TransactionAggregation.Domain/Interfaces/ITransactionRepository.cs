using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;

namespace TransactionAggregation.Domain.Interfaces;

/// <summary>
/// Repository interface for transaction data access
/// </summary>
public interface ITransactionRepository
{
    /// <summary>
    /// Get paginated transactions with optional filtering
    /// </summary>
    Task<(List<Transaction> Items, int TotalCount)> GetPagedAsync(
        string customerId,
        DateTime? startDate,
        DateTime? endDate,
        string? category,
        string? transactionType,
        decimal? minAmount,
        decimal? maxAmount,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all transactions for a customer
    /// </summary>
    Task<List<Transaction>> GetByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Add multiple transactions
    /// </summary>
    Task AddRangeAsync(
        IEnumerable<Transaction> transactions,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if transaction exists by ID
    /// </summary>
    Task<bool> ExistsAsync(
        string transactionId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Save changes to the database
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}