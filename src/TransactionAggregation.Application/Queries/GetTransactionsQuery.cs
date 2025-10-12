using MediatR;
using TransactionAggregation.Application.DTOs;

namespace TransactionAggregation.Application.Queries;

/// <summary>
/// Query to get transactions for a customer with optional filtering
/// CQRS Query - Read operation
/// </summary>
public sealed class GetTransactionsQuery : IRequest<PaginatedResultDto<TransactionDto>>
{
    public string CustomerId { get; init; } = string.Empty;
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public string? Category { get; init; }
    public string? TransactionType { get; init; }
    public decimal? MinAmount { get; init; }
    public decimal? MaxAmount { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 50;

    public GetTransactionsQuery() { }

    public GetTransactionsQuery(
        string customerId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? category = null,
        string? transactionType = null,
        decimal? minAmount = null,
        decimal? maxAmount = null,
        int page = 1,
        int pageSize = 50)
    {
        CustomerId = customerId;
        StartDate = startDate;
        EndDate = endDate;
        Category = category;
        TransactionType = transactionType;
        MinAmount = minAmount;
        MaxAmount = maxAmount;
        Page = page;
        PageSize = pageSize;
    }
}