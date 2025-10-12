using MediatR;
using Microsoft.Extensions.Logging;
using TransactionAggregation.Application.DTOs;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using TransactionAggregation.Application.Interfaces;

namespace TransactionAggregation.Application.Queries;

/// <summary>
/// Handler for GetTransactionsQuery
/// This is where the actual work happens
/// </summary>
public sealed class GetTransactionsQueryHandler
    : IRequestHandler<GetTransactionsQuery, PaginatedResultDto<TransactionDto>>
{
    private readonly ITransactionRepository _repository;
    private readonly ILogger<GetTransactionsQueryHandler> _logger;

    public GetTransactionsQueryHandler(
        ITransactionRepository repository,
        ILogger<GetTransactionsQueryHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PaginatedResultDto<TransactionDto>> Handle(
        GetTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Fetching transactions for customer {CustomerId} - Page {Page} of {PageSize}",
            request.CustomerId,
            request.Page,
            request.PageSize);

        // Fetch from repository
        var transactions = await _repository.GetByCustomerIdAsync(
            request.CustomerId,
            cancellationToken);

        // Guard against null - ensure we have a collection to work with
        var transactionList = transactions ?? new List<Transaction>();

        // Apply filters
        var filtered = ApplyFilters(transactionList, request);

        // Apply pagination
        var paginated = ApplyPagination(filtered, request.Page, request.PageSize);

        _logger.LogInformation(
            "Returning {Count} transactions out of {Total} for customer {CustomerId}",
            paginated.Items.Count,
            paginated.TotalCount,
            request.CustomerId);

        return paginated;
    }

    private IEnumerable<Transaction> ApplyFilters(
        IEnumerable<Transaction> transactions,
        GetTransactionsQuery request)
    {
        var filtered = transactions;

        // Date range filter
        if (request.StartDate.HasValue)
        {
            filtered = filtered.Where(t => t.TransactionDate >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            filtered = filtered.Where(t => t.TransactionDate <= request.EndDate.Value);
        }

        // Category filter
        if (!string.IsNullOrWhiteSpace(request.Category) &&
            Enum.TryParse<TransactionCategory>(request.Category, true, out var category))
        {
            filtered = filtered.Where(t => t.Category == category);
        }

        // Transaction type filter
        if (!string.IsNullOrWhiteSpace(request.TransactionType) &&
            Enum.TryParse<TransactionType>(request.TransactionType, true, out var type))
        {
            filtered = filtered.Where(t => t.TransactionType == type);
        }

        // Amount range filter
        if (request.MinAmount.HasValue)
        {
            filtered = filtered.Where(t => t.Amount >= request.MinAmount.Value);
        }

        if (request.MaxAmount.HasValue)
        {
            filtered = filtered.Where(t => t.Amount <= request.MaxAmount.Value);
        }

        return filtered;
    }

    private PaginatedResultDto<TransactionDto> ApplyPagination(
        IEnumerable<Transaction> transactions,
        int page,
        int pageSize)
    {
        var totalCount = transactions.Count();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = transactions
            .OrderByDescending(t => t.TransactionDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToDto)
            .ToList();

        return new PaginatedResultDto<TransactionDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    private static TransactionDto MapToDto(Transaction transaction)
    {
        return new TransactionDto
        {
            TransactionId = transaction.TransactionId,
            CustomerId = transaction.CustomerId,
            Amount = transaction.Amount,
            Currency = transaction.Currency,
            TransactionType = transaction.TransactionType.ToString(),
            Category = transaction.Category.ToString(),
            MerchantName = transaction.MerchantName,
            MerchantCode = transaction.MerchantCode,
            Description = transaction.Description,
            TransactionDate = transaction.TransactionDate,
            PostingDate = transaction.PostingDate,
            DataSource = transaction.DataSource.ToString(),
            BalanceAfter = transaction.BalanceAfter,
            ReferenceNumber = transaction.ReferenceNumber
        };
    }
}