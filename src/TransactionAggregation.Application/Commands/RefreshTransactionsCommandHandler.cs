using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Interfaces;
using TransactionAggregation.Application.Services;

namespace TransactionAggregation.Application.Commands;

/// <summary>
/// Handler for RefreshTransactionsCommand
/// Orchestrates fetching from multiple data sources, deduplication, and categorization
/// </summary>
public sealed class RefreshTransactionsCommandHandler
    : IRequestHandler<RefreshTransactionsCommand, RefreshTransactionsResult>
{
    private readonly IEnumerable<IDataSourceAdapter> _dataSources;
    private readonly ITransactionRepository _repository;
    private readonly ICategorizationService _categorizationService;
    private readonly ILogger<RefreshTransactionsCommandHandler> _logger;

    public RefreshTransactionsCommandHandler(
        IEnumerable<IDataSourceAdapter> dataSources,
        ITransactionRepository repository,
        ICategorizationService categorizationService,
        ILogger<RefreshTransactionsCommandHandler> logger)
    {
        _dataSources = dataSources;
        _repository = repository;
        _categorizationService = categorizationService;
        _logger = logger;
    }

    public async Task<RefreshTransactionsResult> Handle(
        RefreshTransactionsCommand request,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(
            "Starting transaction refresh for customer {CustomerId} - ForceRefresh: {ForceRefresh}",
            request.CustomerId,
            request.ForceRefresh);

        var errors = new List<string>();
        var allNewTransactions = new List<Transaction>();
        var bySource = new Dictionary<string, int>();

        // Fetch from all data sources in parallel
        var fetchTasks = _dataSources.Select(async source =>
        {
            try
            {
                _logger.LogDebug(
                    "Checking availability of data source {Source}",
                    source.SourceType);

                if (!await source.IsAvailableAsync(cancellationToken))
                {
                    var error = $"Data source {source.SourceType} is unavailable";
                    _logger.LogWarning(error);
                    errors.Add(error);
                    return (source.SourceType, Transactions: Enumerable.Empty<Transaction>());
                }

                _logger.LogInformation(
                    "Fetching transactions from {Source} for customer {CustomerId}",
                    source.SourceType,
                    request.CustomerId);

                var transactions = await source.FetchTransactionsAsync(
                    request.CustomerId,
                    request.StartDate,
                    request.EndDate,
                    cancellationToken);

                var transactionsList = transactions.ToList();

                _logger.LogInformation(
                    "Fetched {Count} transactions from {Source}",
                    transactionsList.Count,
                    source.SourceType);

                return (source.SourceType, Transactions: transactionsList.AsEnumerable());
            }
            catch (Exception ex)
            {
                var error = $"Error fetching from {source.SourceType}: {ex.Message}";
                _logger.LogError(ex, error);
                errors.Add(error);
                return (source.SourceType, Transactions: Enumerable.Empty<Transaction>());
            }
        });

        var fetchResults = await Task.WhenAll(fetchTasks);

        // Aggregate results
        foreach (var (sourceType, transactions) in fetchResults)
        {
            var transactionsList = transactions.ToList();
            bySource[sourceType.ToString()] = transactionsList.Count;
            allNewTransactions.AddRange(transactionsList);
        }

        var totalFetched = allNewTransactions.Count;

        _logger.LogInformation(
            "Fetched total of {TotalCount} transactions from {SourceCount} sources",
            totalFetched,
            bySource.Count);

        // Remove duplicates
        var (deduplicated, duplicatesRemoved) = await DeduplicateTransactions(
            allNewTransactions,
            request.CustomerId,
            cancellationToken);

        var newTransactionCount = deduplicated.Count;

        _logger.LogInformation(
            "Removed {DuplicateCount} duplicates, {NewCount} new transactions remain",
            duplicatesRemoved,
            newTransactionCount);

        // Categorize transactions
        var categorized = await _categorizationService.CategorizeTransactionsAsync(
            deduplicated,
            cancellationToken);

        var categorizedList = categorized.ToList();
        var categorizedCount = categorizedList.Count(t =>
            t.Category != Domain.Enums.TransactionCategory.Uncategorized);

        _logger.LogInformation(
            "Categorized {CategorizedCount} out of {TotalCount} transactions",
            categorizedCount,
            newTransactionCount);

        // Save to repository

        if (categorizedList.Any())
        {
            await _repository.AddRangeAsync(categorizedList, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Saved {Count} new transactions for customer {CustomerId}",
                categorizedList.Count,
                request.CustomerId);
        }

        stopwatch.Stop();

        // Build result object in one go (object initializer)
        var result = new RefreshTransactionsResult
        {
            CustomerId = request.CustomerId,
            TotalFetched = totalFetched,
            NewTransactions = newTransactionCount,
            DuplicatesRemoved = duplicatesRemoved,
            Categorized = categorizedCount,
            BySource = bySource,
            Duration = stopwatch.Elapsed,
            Errors = errors
        };

        _logger.LogInformation(
            "Transaction refresh completed for customer {CustomerId} in {Duration}ms - " +
            "Fetched: {Fetched}, New: {New}, Duplicates: {Duplicates}, Categorized: {Categorized}",
            request.CustomerId,
            result.Duration.TotalMilliseconds,
            result.TotalFetched,
            result.NewTransactions,
            result.DuplicatesRemoved,
            result.Categorized);

        return result;
    }

    private async Task<(List<Transaction> Deduplicated, int DuplicatesRemoved)> DeduplicateTransactions(
        List<Transaction> transactions,
        string customerId,
        CancellationToken cancellationToken)
    {
        if (!transactions.Any())
        {
            return (new List<Transaction>(), 0);
        }

        // Get existing transactions for comparison
        var existingTransactions = await _repository.GetByCustomerIdAsync(
            customerId,
            cancellationToken);

        var existingList = existingTransactions.ToList();
        var deduplicated = new List<Transaction>();
        var duplicateCount = 0;

        foreach (var transaction in transactions)
        {
            // Check if already exists by ID
            if (await _repository.ExistsAsync(transaction.TransactionId, cancellationToken))
            {
                duplicateCount++;
                _logger.LogDebug(
                    "Transaction {TransactionId} already exists, skipping",
                    transaction.TransactionId);
                continue;
            }

            // Check for potential duplicates using business logic
            var isDuplicate = existingList.Any(existing =>
                existing.IsPotentialDuplicateOf(transaction)) ||
                deduplicated.Any(newTxn =>
                newTxn.IsPotentialDuplicateOf(transaction));

            if (isDuplicate)
            {
                duplicateCount++;
                _logger.LogDebug(
                    "Transaction {TransactionId} is potential duplicate, skipping",
                    transaction.TransactionId);
                continue;
            }

            deduplicated.Add(transaction);
        }

        return (deduplicated, duplicateCount);
    }
}