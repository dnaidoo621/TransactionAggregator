using Microsoft.EntityFrameworkCore;
using TransactionAggregation.Domain.Interfaces;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using TransactionAggregation.Infrastructure.Persistence;

namespace TransactionAggregation.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly TransactionDbContext _context;

    public TransactionRepository(TransactionDbContext context)
    {
        _context = context;
    }

    public async Task<(List<Transaction> Items, int TotalCount)> GetPagedAsync(
        string customerId,
        DateTime? startDate,
        DateTime? endDate,
        string? category,
        string? transactionType,
        decimal? minAmount,
        decimal? maxAmount,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // Start with base query
        var query = _context.Transactions.AsQueryable();

        // Filter by customer
        query = query.Where(t => t.CustomerId == customerId);

        // Date range filters
        if (startDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate <= endDate.Value);
        }

        // Category filter - Convert string parameter to enum
        if (!string.IsNullOrWhiteSpace(category))
        {
            // Try to parse the category string to TransactionCategory enum
            if (Enum.TryParse<TransactionCategory>(category, ignoreCase: true, out var categoryEnum))
            {
                query = query.Where(t => t.Category == categoryEnum);
            }
        }

        // Transaction type filter - Convert string parameter to enum
        if (!string.IsNullOrWhiteSpace(transactionType))
        {
            // Try to parse the transaction type string to TransactionType enum
            if (Enum.TryParse<TransactionType>(transactionType, ignoreCase: true, out var typeEnum))
            {
                query = query.Where(t => t.TransactionType == typeEnum);
            }
        }

        // Amount range filters
        if (minAmount.HasValue)
        {
            query = query.Where(t => t.Amount >= minAmount.Value);
        }

        if (maxAmount.HasValue)
        {
            query = query.Where(t => t.Amount <= maxAmount.Value);
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply ordering and pagination
        var items = await query
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<List<Transaction>> GetByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<Transaction> transactions,
        CancellationToken cancellationToken = default)
    {
        await _context.Transactions.AddRangeAsync(transactions, cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        string transactionId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .AnyAsync(t => t.TransactionId == transactionId, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}