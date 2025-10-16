using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using TransactionAggregation.Domain.Interfaces;
using TransactionAggregation.Infrastructure.Configuration;

namespace TransactionAggregation.Infrastructure.DataSources;

/// <summary>
/// Mock adapter for ATM Network
/// Simulates ATM transaction system
/// Production: Replace with actual ATM network API integration
/// </summary>
public sealed class AtmNetworkAdapter : IDataSourceAdapter
{
    private readonly ILogger<AtmNetworkAdapter> _logger;
    private readonly Random _random = new();
    private readonly List<MerchantInfo> _merchants;

    public DataSource SourceType => DataSource.AtmNetwork;

    public AtmNetworkAdapter(ILogger<AtmNetworkAdapter> logger, IOptions<MerchantDataConfiguration> merchantConfig)
    {
        _logger = logger;
        _merchants = merchantConfig.Value.AtmNetworkMerchants ?? new List<MerchantInfo>();

        if (_merchants.Count == 0)
        {
            _logger.LogWarning("No ATM Network merchants configured, using fallback defaults");
            _merchants = GetDefaultMerchants();
        }
    }

    private static List<MerchantInfo> GetDefaultMerchants()
    {
        return new List<MerchantInfo>
        {
            new() { Name = "Generic ATM", MerchantCode = "6011", Description = "ATM Cash Withdrawal" }
        };
    }

    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        // Simulate 99.8% uptime
        var isAvailable = _random.Next(500) != 0;

        _logger.LogDebug(
            "ATM Network availability check: {IsAvailable}",
            isAvailable);

        return Task.FromResult(isAvailable);
    }

    public async Task<IEnumerable<Transaction>> FetchTransactionsAsync(
        string customerId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Fetching transactions from ATM Network for customer {CustomerId}",
            customerId);

        // Simulate moderate latency
        await Task.Delay(_random.Next(80, 200), cancellationToken);

        var transactions = new List<Transaction>();
        var transactionCount = _random.Next(5, 20); // Fewer ATM transactions

        var now = DateTime.UtcNow;
        var start = startDate ?? now.AddMonths(-1);
        var end = endDate ?? now;

        for (int i = 0; i < transactionCount; i++)
        {
            var transactionDate = GenerateRandomDate(start, end);
            var transaction = GenerateAtmTransaction(customerId, transactionDate, i);
            transactions.Add(transaction);
        }

        _logger.LogInformation(
            "Fetched {Count} transactions from ATM Network for customer {CustomerId}",
            transactions.Count,
            customerId);

        return transactions;
    }

    private Transaction GenerateAtmTransaction(string customerId, DateTime transactionDate, int sequence)
    {
        var merchant = _merchants[_random.Next(_merchants.Count)];

        // ATM transactions are typically withdrawals or deposits
        var isWithdrawal = _random.Next(10) < 9; // 90% withdrawals
        var transactionType = isWithdrawal ? TransactionType.Debit : TransactionType.Credit;

        // ATM amounts are usually round numbers
        var baseAmount = _random.Next(1, 21) * 100; // R100, R200, ... R2000
        var amount = (decimal)baseAmount;

        var description = isWithdrawal
            ? $"ATM Withdrawal - {merchant.Name}"
            : $"ATM Deposit - {merchant.Name}";

        return new Transaction(
            transactionId: $"ATM-{customerId}-{transactionDate:yyyyMMddHHmm}-{sequence:D3}",
            customerId: customerId,
            amount: amount,
            currency: "ZAR",
            transactionType: transactionType,
            description: description,
            transactionDate: transactionDate,
            postingDate: transactionDate.AddMinutes(_random.Next(5, 30)),
            dataSource: DataSource.AtmNetwork,
            category: TransactionCategory.Uncategorized,
            merchantName: merchant.Name,
            merchantCode: merchant.MerchantCode,
            balanceAfter: null,
            referenceNumber: $"REF-ATM-{Guid.NewGuid():N}"[..20]
        );
    }

    private DateTime GenerateRandomDate(DateTime start, DateTime end)
    {
        var range = (end - start).TotalMinutes;
        var randomMinutes = _random.NextDouble() * range;
        return start.AddMinutes(randomMinutes);
    }
}