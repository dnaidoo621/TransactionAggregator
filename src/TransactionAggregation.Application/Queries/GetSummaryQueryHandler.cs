using MediatR;
using Microsoft.Extensions.Logging;
using TransactionAggregation.Application.DTOs;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using TransactionAggregation.Domain.Interfaces;

namespace TransactionAggregation.Application.Queries;

public sealed class GetSpendingSummaryQueryHandler
    : IRequestHandler<GetSpendingSummaryQuery, SpendingSummaryDto>
{
    private readonly ITransactionRepository _repository;
    private readonly ILogger<GetSpendingSummaryQueryHandler> _logger;

    public GetSpendingSummaryQueryHandler(
        ITransactionRepository repository,
        ILogger<GetSpendingSummaryQueryHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<SpendingSummaryDto> Handle(
        GetSpendingSummaryQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Generating spending summary for customer {CustomerId}",
            request.CustomerId);

        var transactions = await _repository.GetByCustomerIdAsync(
            request.CustomerId,
            cancellationToken);

        // Apply date filters
        var filtered = transactions.AsEnumerable();

        if (request.StartDate.HasValue)
        {
            filtered = filtered.Where(t => t.TransactionDate >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            filtered = filtered.Where(t => t.TransactionDate <= request.EndDate.Value);
        }

        var transactionsList = filtered.ToList();

        // Calculate summary
        var summary = CalculateSummary(request.CustomerId, transactionsList, request);

        _logger.LogInformation(
            "Generated summary for customer {CustomerId}: {TotalTransactions} transactions, Net: {NetAmount:C}",
            request.CustomerId,
            summary.TotalTransactions,
            summary.NetAmount);

        return summary;
    }

    private SpendingSummaryDto CalculateSummary(
        string customerId,
        List<Transaction> transactions,
        GetSpendingSummaryQuery request)
    {
        var totalDebits = transactions
            .Where(t => t.TransactionType == TransactionType.Debit)
            .Sum(t => t.Amount);

        var totalCredits = transactions
            .Where(t => t.TransactionType == TransactionType.Credit)
            .Sum(t => t.Amount);

        var netAmount = totalCredits - totalDebits;

        var averageTransaction = transactions.Any()
            ? transactions.Average(t => t.Amount)
            : 0;

        // Calculate category breakdown
        var categories = CalculateCategoryBreakdown(transactions, totalDebits);

        // Calculate by source
        var bySource = transactions
            .GroupBy(t => t.DataSource.ToString())
            .ToDictionary(
                g => g.Key,
                g => g.Sum(t => t.Amount));

        return new SpendingSummaryDto
        {
            CustomerId = customerId,
            PeriodStart = request.StartDate ?? transactions.MinBy(t => t.TransactionDate)?.TransactionDate ?? DateTime.UtcNow,
            PeriodEnd = request.EndDate ?? transactions.MaxBy(t => t.TransactionDate)?.TransactionDate ?? DateTime.UtcNow,
            TotalTransactions = transactions.Count,
            TotalDebits = totalDebits,
            TotalCredits = totalCredits,
            NetAmount = netAmount,
            AverageTransaction = averageTransaction,
            Categories = categories,
            BySource = bySource
        };
    }

    private List<CategorySummaryDto> CalculateCategoryBreakdown(
        List<Transaction> transactions,
        decimal totalDebits)
    {
        return transactions
            .Where(t => t.TransactionType == TransactionType.Debit)
            .GroupBy(t => t.Category)
            .Select(g => new CategorySummaryDto
            {
                Category = g.Key.ToString(),
                TransactionCount = g.Count(),
                TotalAmount = g.Sum(t => t.Amount),
                Percentage = totalDebits > 0 ? (g.Sum(t => t.Amount) / totalDebits) * 100 : 0,
                AverageAmount = g.Average(t => t.Amount)
            })
            .OrderByDescending(c => c.TotalAmount)
            .ToList();
    }
}