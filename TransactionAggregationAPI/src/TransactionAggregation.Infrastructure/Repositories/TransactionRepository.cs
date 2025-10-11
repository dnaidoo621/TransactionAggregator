using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Interfaces;
using TransactionAggregation.Infrastructure.Persistence;

namespace TransactionAggregation.Infrastructure.Repositories;

/// <summary>
/// Entity Framework Core implementation of ITransactionRepository
/// Production-grade with proper async/await and query optimization
/// </summary>
public sealed class TransactionRepository : ITransactionRepository
{
    private readonly TransactionDbContext _context;
    private readonly ILogger<TransactionRepository> _logger;

    public TransactionRepository(
        TransactionDbContext context,
        ILogger<TransactionRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Transaction>> GetByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Fetching transactions for customer {CustomerId}", customerId);

        var transactions = await _context.Transactions
            .AsNoTracking()  // Read-only query - better performance
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync(cancellationToken);

        _logger.LogDebug(
            "Found {Count} transactions for customer {CustomerId}",
            transactions.Count,
            customerId);

        return transactions;
    }

    public async Task<IEnumerable<Transaction>> GetByCustomerIdAndDateRangeAsync(
        string customerId,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "Fetching transactions for customer {CustomerId} between {StartDate} and {EndDate}",
            customerId,
            startDate,
            endDate);

        var transactions = await _context.Transactions
            .AsNoTracking()
            .Where(t => t.CustomerId == customerId
                     && t.TransactionDate >= startDate
                     && t.TransactionDate <= endDate)
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync(cancellationToken);

        _logger.LogDebug(
            "Found {Count} transactions for customer {CustomerId} in date range",
            transactions.Count,
            customerId);

        return transactions;
    }

    public async Task<Transaction?> GetByIdAsync(
        string transactionId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Fetching transaction {TransactionId}", transactionId);

        var transaction = await _context.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TransactionId == transactionId, cancellationToken);

        if (transaction == null)
        {
            _logger.LogDebug("Transaction {TransactionId} not found", transactionId);
        }

        return transaction;
    }

    public async Task AddAsync(
        Transaction transaction,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "Adding transaction {TransactionId} for customer {CustomerId}",
            transaction.TransactionId,
            transaction.CustomerId);

        await _context.Transactions.AddAsync(transaction, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Added transaction {TransactionId} for customer {CustomerId} - Amount: {Amount:C} {Currency}",
            transaction.TransactionId,
            transaction.CustomerId,
            transaction.Amount,
            transaction.Currency);
    }

    public async Task AddRangeAsync(
        IEnumerable<Transaction> transactions,
        CancellationToken cancellationToken = default)
    {
        var transactionsList = transactions.ToList();

        _logger.LogDebug("Adding {Count} transactions in batch", transactionsList.Count);

        await _context.Transactions.AddRangeAsync(transactionsList, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Added {Count} transactions in batch",
            transactionsList.Count);
    }

    public async Task<bool> ExistsAsync(
        string transactionId,
        CancellationToken cancellationToken = default)
    {
        var exists = await _context.Transactions
            .AsNoTracking()
            .AnyAsync(t => t.TransactionId == transactionId, cancellationToken);

        _logger.LogTrace(
            "Transaction {TransactionId} exists: {Exists}",
            transactionId,
            exists);

        return exists;
    }
}