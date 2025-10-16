using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using TransactionAggregation.Domain.Interfaces;
using TransactionAggregation.Infrastructure.Configuration;

namespace TransactionAggregation.Infrastructure.DataSources;

/// <summary>
/// Mock adapter for Mobile Banking System
/// Simulates modern mobile app with real-time transactions
/// Production: Replace with actual mobile banking API integration
/// </summary>
public sealed class MobileBankingAdapter : IDataSourceAdapter
{
    private readonly ILogger<MobileBankingAdapter> _logger;
    private readonly Random _random = new();
    private readonly List<MerchantInfo> _merchants;

    public DataSource SourceType => DataSource.MobileBanking;

    public MobileBankingAdapter(ILogger<MobileBankingAdapter> logger, IOptions<MerchantDataConfiguration> merchantConfig)
    {
        _logger = logger;
        _merchants = merchantConfig.Value.MobileBankingMerchants ?? new List<MerchantInfo>();

        if (_merchants.Count == 0)
        {
            _logger.LogWarning("No Mobile Banking merchants configured, using fallback defaults");
            _merchants = GetDefaultMerchants();
        }
    }

    private static List<MerchantInfo> GetDefaultMerchants()
    {
        return new List<MerchantInfo>
        {
            new() { Name = "Generic Mobile Merchant", MerchantCode = "5999", Description = "Generic Mobile Purchase" }
        };
    }

    public Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default)
    {
        // Simulate 99.5% uptime (mobile systems slightly less reliable)
        var isAvailable = _random.Next(200) != 0;

        _logger.LogDebug(
            "Mobile Banking availability check: {IsAvailable}",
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
            "Fetching transactions from Mobile Banking for customer {CustomerId}",
            customerId);

        // Simulate fast API response (mobile is modern/fast)
        await Task.Delay(_random.Next(50, 150), cancellationToken);

        var transactions = new List<Transaction>();
        var transactionCount = _random.Next(15, 40);

        var now = DateTime.UtcNow;
        var start = startDate ?? now.AddMonths(-1);
        var end = endDate ?? now;

        for (int i = 0; i < transactionCount; i++)
        {
            var transactionDate = GenerateRandomDate(start, end);
            var transaction = GenerateMobileTransaction(customerId, transactionDate, i);
            transactions.Add(transaction);
        }

        _logger.LogInformation(
            "Fetched {Count} transactions from Mobile Banking for customer {CustomerId}",
            transactions.Count,
            customerId);

        return transactions;
    }

    private Transaction GenerateMobileTransaction(string customerId, DateTime transactionDate, int sequence)
    {
        var merchant = _merchants[_random.Next(_merchants.Count)];


        var baseAmount = _random.Next(25, 800);
        var cents = (decimal)_random.NextDouble() * 0.99m;
        var amount = baseAmount + cents;

        var transactionType = _random.Next(10) < 9 ? TransactionType.Debit : TransactionType.Credit;

        return new Transaction(
            transactionId: $"MOB-{customerId}-{transactionDate:yyyyMMddHHmmss}-{sequence:D3}",
            customerId: customerId,
            amount: Math.Round(amount, 2),
            currency: "ZAR",
            transactionType: transactionType,
            description: merchant.Description,
            transactionDate: transactionDate,
            postingDate: transactionDate.AddMinutes(_random.Next(1, 5)), // Near real-time
            dataSource: DataSource.MobileBanking,
            category: TransactionCategory.Uncategorized,
            merchantName: merchant.Name,
            merchantCode: merchant.MerchantCode,
            balanceAfter: null,
            referenceNumber: $"REF-MOB-{Guid.NewGuid():N}"[..20]
        );
    }

    private DateTime GenerateRandomDate(DateTime start, DateTime end)
    {
        var range = (end - start).TotalMinutes;
        var randomMinutes = _random.NextDouble() * range;
        return start.AddMinutes(randomMinutes);
    }
}