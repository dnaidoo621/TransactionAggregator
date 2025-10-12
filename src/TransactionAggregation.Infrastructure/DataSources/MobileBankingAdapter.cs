using Microsoft.Extensions.Logging;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using TransactionAggregation.Domain.Interfaces;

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

    public DataSource SourceType => DataSource.MobileBanking;

    public MobileBankingAdapter(ILogger<MobileBankingAdapter> logger)
    {
        _logger = logger;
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
        var merchants = new[]
        {
        ("Uber", "4121", "Uber Trip - Johannesburg"),
        ("Bolt", "4121", "Bolt Ride - Cape Town"),
        ("Takealot", "5999", "Takealot Online - Purchase"),
        ("Netflix", "7841", "Netflix Subscription"),
        ("Spotify", "5815", "Spotify Premium Subscription"),
        ("Nando's", "5814", "Nando's - Table 12"),
        ("McDonald's", "5814", "McDonald's Drive-Thru"),
        ("KFC", "5814", "KFC Streetwise"),
        ("Vodacom", "4814", "Vodacom Airtime Top-up"),
        ("Steam", "5816", "Steam Gaming Purchase"),
        ("Zapper Payment", "6012", "Zapper - Merchant Payment"),
        ("SnapScan", "6012", "SnapScan QR Payment"),
        ("Send iMali Transfer", "6538", "Send iMali to +27XXXXXXXXX")
    };

        var merchant = merchants[_random.Next(merchants.Length)];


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
            description: merchant.Item3,
            transactionDate: transactionDate,
            postingDate: transactionDate.AddMinutes(_random.Next(1, 5)), // Near real-time
            dataSource: DataSource.MobileBanking,
            category: TransactionCategory.Uncategorized,
            merchantName: merchant.Item1,
            merchantCode: merchant.Item2,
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