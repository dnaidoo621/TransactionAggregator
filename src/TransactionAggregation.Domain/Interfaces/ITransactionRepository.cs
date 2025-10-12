using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;

namespace TransactionAggregation.Domain.Interfaces;

/// <summary>
/// Repository interface for transaction data access
/// </summary>
public interface ITransactionRepository
{
    Task<IEnumerable<Transaction>> GetByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Transaction>> GetByCustomerIdAndDateRangeAsync(
        string customerId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default);

    Task<Transaction?> GetByIdAsync(
        string transactionId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Transaction transaction,
        CancellationToken cancellationToken = default);

    Task AddRangeAsync(
        IEnumerable<Transaction> transactions,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(
        string transactionId,
        CancellationToken cancellationToken = default);
}