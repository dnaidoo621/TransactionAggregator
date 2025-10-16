using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using TransactionAggregation.Domain.Interfaces;
using TransactionAggregation.Infrastructure.Configuration;

namespace TransactionAggregation.Infrastructure.DataSources;

/// <summary>
/// Mock adapter for Core Banking System
/// Simulates legacy mainframe system with batch processing
/// Production: Replace with actual API integration to core banking
/// </summary>
public sealed class CoreBankingAdapter : IDataSourceAdapter
{
    private readonly ILogger<CoreBankingAdapter> _logger;
    private readonly Random _random = new();
    private readonly List<MerchantInfo> _merchants;

    public DataSource SourceType => DataSource.CoreBanking;

    public CoreBankingAdapter(ILogger<CoreBankingAdapter> logger, IOptions<MerchantDataConfiguration> merchantConfig)
    {
        _logger = logger;
        _merchants = merchantConfig.Value.CoreBankingMerchants ?? new List<MerchantInfo>();

        if (_merchants.Count == 0)
        {
            _logger.LogWarning("No Core Banking merchants configured, using fallback defaults");
            _merchants = GetDefaultMerchants();
        }
    }

    private static List<MerchantInfo> GetDefaultMerchants()
    {
        return new List<MerchantInfo>
        {
            new() { Name = "Generic Retailer", MerchantCode = "5999", Description = "Generic Purchase" }
        };
    }

    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        // Simulate 99.9% uptime
        var isAvailable = _random.Next(1000) != 0;

        _logger.LogDebug(
            "Core Banking availability check: {IsAvailable}",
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
            "Fetching transactions from Core Banking for customer {CustomerId}",
            customerId);

        // Simulate network latency (core banking is slower - legacy system)
        await Task.Delay(_random.Next(100, 300), cancellationToken);

        var transactions = new List<Transaction>();
        var transactionCount = _random.Next(20, 50);

        var now = DateTime.UtcNow;
        var start = startDate ?? now.AddMonths(-1);
        var end = endDate ?? now;

        for (int i = 0; i < transactionCount; i++)
        {
            var transactionDate = GenerateRandomDate(start, end);
            var transaction = GenerateCoreTransaction(customerId, transactionDate, i);
            transactions.Add(transaction);
        }

        _logger.LogInformation(
            "Fetched {Count} transactions from Core Banking for customer {CustomerId}",
            transactions.Count,
            customerId);

        return transactions;
    }

    private Transaction GenerateCoreTransaction(string customerId, DateTime transactionDate, int sequence)
    {
        var merchant = _merchants[_random.Next(_merchants.Count)];


        var baseAmount = _random.Next(50, 2000);
        var cents = (decimal)_random.NextDouble() * 0.99m;
        var amount = baseAmount + cents;

        var transactionType = _random.Next(10) < 8 ? TransactionType.Debit : TransactionType.Credit;

        return new Transaction(
            transactionId: $"CORE-{customerId}-{transactionDate:yyyyMMdd}-{sequence:D4}",
            customerId: customerId,
            amount: Math.Round(amount, 2),
            currency: "ZAR",
            transactionType: transactionType,
            description: merchant.Description,
            transactionDate: transactionDate,
            postingDate: transactionDate.AddHours(_random.Next(2, 24)),
            dataSource: DataSource.CoreBanking,
            category: TransactionCategory.Uncategorized,
            merchantName: merchant.Name,
            merchantCode: merchant.MerchantCode,
            balanceAfter: null,
            referenceNumber: $"REF-CORE-{Guid.NewGuid():N}"[..20]
        );
    }

    private DateTime GenerateRandomDate(DateTime start, DateTime end)
    {
        var range = (end - start).TotalMinutes;
        var randomMinutes = _random.NextDouble() * range;
        return start.AddMinutes(randomMinutes);
    }
}