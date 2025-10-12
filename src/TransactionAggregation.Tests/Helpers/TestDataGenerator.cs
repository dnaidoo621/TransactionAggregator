using Bogus;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;

namespace TransactionAggregation.Tests.Helpers;

/// <summary>
/// Generates realistic test data for financial transactions
/// Uses Bogus library for consistent, reproducible test data
/// </summary>
public static class TestDataGenerator
{
    private static readonly Faker _faker = new Faker();

    public static Transaction CreateValidTransaction(
        string? customerId = null,
        string? transactionId = null,
        DataSource? dataSource = null,
        TransactionCategory? category = null)
    {
        var txnId = transactionId ?? $"TXN-{_faker.Random.AlphaNumeric(10).ToUpper()}";
        var custId = customerId ?? $"CUST{_faker.Random.Number(1, 9999):D4}";
        var amount = _faker.Finance.Amount(10, 5000);
        var currency = "ZAR";
        var transactionType = _faker.PickRandom<TransactionType>();
        var description = _faker.Lorem.Sentence();
        var transactionDate = _faker.Date.Recent(30);
        var postingDate = transactionDate.AddHours(_faker.Random.Number(1, 24));
        var source = dataSource ?? _faker.PickRandom<DataSource>();
        var cat = category ?? _faker.PickRandom<TransactionCategory>();
        var merchantName = _faker.Company.CompanyName();
        var merchantCode = _faker.Random.Number(1000, 9999).ToString();
        var balanceAfter = _faker.Finance.Amount(100, 10000);
        var referenceNumber = $"REF-{_faker.Random.AlphaNumeric(12).ToUpper()}";

        return new Transaction(
            transactionId: txnId,
            customerId: custId,
            amount: amount,
            currency: currency,
            transactionType: transactionType,
            description: description,
            transactionDate: transactionDate,
            postingDate: postingDate,
            dataSource: source,
            category: cat,
            merchantName: merchantName,
            merchantCode: merchantCode,
            balanceAfter: balanceAfter,
            referenceNumber: referenceNumber
        );
    }

    public static List<Transaction> CreateTransactionList(
        int count,
        string? customerId = null)
    {
        var transactions = new List<Transaction>();
        var actualCustomerId = customerId ?? $"CUST{_faker.Random.Number(1, 9999):D4}";

        for (int i = 0; i < count; i++)
        {
            transactions.Add(CreateValidTransaction(actualCustomerId));
        }

        return transactions;
    }

    public static Transaction CreateDuplicateTransaction(Transaction original)
    {
        // Create a duplicate with same key attributes but different ID and source
        return new Transaction(
            transactionId: $"TXN-{_faker.Random.AlphaNumeric(10).ToUpper()}", // Different ID
            customerId: original.CustomerId,
            amount: original.Amount, // Same amount
            currency: original.Currency,
            transactionType: original.TransactionType,
            description: original.Description,
            transactionDate: original.TransactionDate, // Same date
            postingDate: original.PostingDate,
            dataSource: DataSource.MobileBanking, // Different source
            category: original.Category,
            merchantName: original.MerchantName, // Same merchant
            merchantCode: original.MerchantCode,
            balanceAfter: original.BalanceAfter,
            referenceNumber: $"REF-{_faker.Random.AlphaNumeric(12).ToUpper()}"
        );
    }
}