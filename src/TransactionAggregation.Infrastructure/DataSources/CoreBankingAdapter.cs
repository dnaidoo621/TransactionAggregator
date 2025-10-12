using Microsoft.Extensions.Logging;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using TransactionAggregation.Domain.Interfaces;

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

    public DataSource SourceType => DataSource.CoreBanking;

    public CoreBankingAdapter(ILogger<CoreBankingAdapter> logger)
    {
        _logger = logger;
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
        var merchants = new[]
        {
        ("Woolworths", "5411", "Woolworths Food - Payment"),
        ("Pick n Pay", "5411", "Pick n Pay Stores - Purchase"),
        ("Checkers", "5411", "Checkers Supermarket - Payment"),
        ("Spar", "5411", "Spar Convenience - Purchase"),
        ("Edgars", "5691", "Edgars Clothing - Purchase"),
        ("Clicks", "5912", "Clicks Pharmacy - Payment"),
        ("Dis-Chem", "5912", "Dis-Chem Pharmacy - Purchase"),
        ("Capitec ATM", "5542", "Capitec ATM Withdrawal"),
        ("Municipal Account", "4900", "City of Cape Town - Rates"),
        ("Insurance", "6300", "Old Mutual Insurance - Premium")
    };

        var merchant = merchants[_random.Next(merchants.Length)];

       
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
            description: merchant.Item3,
            transactionDate: transactionDate,
            postingDate: transactionDate.AddHours(_random.Next(2, 24)),
            dataSource: DataSource.CoreBanking,
            category: TransactionCategory.Uncategorized,
            merchantName: merchant.Item1,
            merchantCode: merchant.Item2,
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