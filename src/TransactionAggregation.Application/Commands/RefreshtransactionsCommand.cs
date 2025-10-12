using MediatR;

namespace TransactionAggregation.Application.Commands;

/// <summary>
/// Command to refresh transactions from all data sources
/// CQRS Command - Write operation that triggers data aggregation
/// </summary>
public sealed class RefreshTransactionsCommand : IRequest<RefreshTransactionsResult>
{
    public string CustomerId { get; init; } = string.Empty;
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public bool ForceRefresh { get; init; }

    public RefreshTransactionsCommand() { }

    public RefreshTransactionsCommand(
        string customerId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        bool forceRefresh = false)
    {
        CustomerId = customerId;
        StartDate = startDate;
        EndDate = endDate;
        ForceRefresh = forceRefresh;
    }
}

/// <summary>
/// Result of refresh operation with metrics
/// </summary>
public sealed class RefreshTransactionsResult
{
    public string CustomerId { get; init; } = string.Empty;
    public int TotalFetched { get; init; }
    public int NewTransactions { get; init; }
    public int DuplicatesRemoved { get; init; }
    public int Categorized { get; init; }
    public Dictionary<string, int> BySource { get; init; } = new();
    public TimeSpan Duration { get; init; }
    public List<string> Errors { get; init; } = new();
}