using MediatR;
using TransactionAggregation.Application.DTOs;

namespace TransactionAggregation.Application.Queries;

/// <summary>
/// Query to get spending summary for a customer
/// </summary>
public sealed class GetSpendingSummaryQuery : IRequest<SpendingSummaryDto>
{
    public string CustomerId { get; init; } = string.Empty;
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }

    public GetSpendingSummaryQuery() { }

    public GetSpendingSummaryQuery(
        string customerId,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        CustomerId = customerId;
        StartDate = startDate;
        EndDate = endDate;
    }
}