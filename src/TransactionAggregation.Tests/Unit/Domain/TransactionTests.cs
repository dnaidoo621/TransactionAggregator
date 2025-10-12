using FluentAssertions;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using TransactionAggregation.Tests.Helpers;
using Xunit;

namespace TransactionAggregation.Tests.Unit.Domain;

/// <summary>
/// Unit tests for Transaction domain entity
/// Financial Requirement: Validate business rules and constraints
/// Tests immutable entity pattern with constructor validation
/// </summary>
public class TransactionTests
{
    [Fact]
    public void Transaction_ShouldBeCreatedWithValidProperties()
    {
        // Arrange & Act
        var transaction = TestDataGenerator.CreateValidTransaction();

        // Assert
        transaction.Should().NotBeNull();
        transaction.TransactionId.Should().NotBeNullOrEmpty();
        transaction.CustomerId.Should().NotBeNullOrEmpty();
        transaction.Amount.Should().BeGreaterThan(0);
        transaction.Currency.Should().Be("ZAR");
        transaction.TransactionDate.Should().BeBefore(DateTime.UtcNow.AddDays(1));
    }

    [Theory]
    [InlineData(10.50)]
    [InlineData(1000.99)]
    [InlineData(0.01)]
    public void Transaction_ShouldAcceptValidPositiveAmounts(decimal amount)
    {
        // Arrange & Act
        var transaction = new Transaction(
            transactionId: "TXN001",
            customerId: "CUST001",
            amount: amount,
            currency: "ZAR",
            transactionType: TransactionType.Debit,
            description: "Test transaction",
            transactionDate: DateTime.UtcNow,
            postingDate: DateTime.UtcNow,
            dataSource: DataSource.CoreBanking,
            category: TransactionCategory.Groceries,
            merchantName: "Test Merchant",
            merchantCode: "5411",
            balanceAfter: 1000,
            referenceNumber: "REF001"
        );

        // Assert
        transaction.Amount.Should().Be(amount);
        transaction.Amount.Should().BeGreaterThan(0);
    }

    [Fact]
    public void Transaction_ShouldHaveCorrectDataSource()
    {
        // Arrange & Act
        var transaction = TestDataGenerator.CreateValidTransaction(
            dataSource: DataSource.CoreBanking);

        // Assert
        transaction.DataSource.Should().Be(DataSource.CoreBanking);
        Enum.IsDefined(typeof(DataSource), transaction.DataSource).Should().BeTrue();
    }

    [Fact]
    public void Transaction_ShouldHaveValidTransactionType()
    {
        // Arrange & Act
        var debitTransaction = new Transaction(
            "TXN001", "CUST001", 100, "ZAR", TransactionType.Debit, "Debit test",
            DateTime.UtcNow, DateTime.UtcNow, DataSource.CoreBanking,
            TransactionCategory.Shopping, "Merchant", "1234", 900, "REF001");

        var creditTransaction = new Transaction(
            "TXN002", "CUST001", 200, "ZAR", TransactionType.Credit, "Credit test",
            DateTime.UtcNow, DateTime.UtcNow, DataSource.CoreBanking,
            TransactionCategory.Shopping, "Merchant", "1234", 1100, "REF002");

        // Assert
        debitTransaction.TransactionType.Should().Be(TransactionType.Debit);
        creditTransaction.TransactionType.Should().Be(TransactionType.Credit);

        Enum.IsDefined(typeof(TransactionType), debitTransaction.TransactionType)
            .Should().BeTrue();
    }

    [Fact]
    public void Transaction_ShouldHaveTimestamps()
    {
        // Arrange & Act
        var transaction = TestDataGenerator.CreateValidTransaction();

        // Assert
        transaction.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        transaction.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Transaction_ShouldSupportDecimalPrecision()
    {
        // Arrange
        var preciseAmount = 1234.56m;

        // Act
        var transaction = new Transaction(
            "TXN001", "CUST001", preciseAmount, "ZAR", TransactionType.Debit, "Precision test",
            DateTime.UtcNow, DateTime.UtcNow, DataSource.CoreBanking,
            TransactionCategory.Shopping, "Merchant", "1234", 900, "REF001");

        // Assert
        transaction.Amount.Should().Be(preciseAmount);
        transaction.Amount.Should().Be(1234.56m); // No floating-point errors
    }

    [Theory]
    [InlineData("ZAR")]
    [InlineData("USD")]
    [InlineData("EUR")]
    [InlineData("GBP")]
    public void Transaction_ShouldAcceptValidCurrencyCodes(string currencyCode)
    {
        // Arrange & Act
        var transaction = new Transaction(
            "TXN001", "CUST001", 100, currencyCode, TransactionType.Debit, "Currency test",
            DateTime.UtcNow, DateTime.UtcNow, DataSource.CoreBanking,
            TransactionCategory.Shopping, "Merchant", "1234", 900, "REF001");

        // Assert
        transaction.Currency.Should().Be(currencyCode);
        transaction.Currency.Length.Should().Be(3);
    }

    [Fact]
    public void Transaction_PostingDateShouldBeAfterOrEqualToTransactionDate()
    {
        // Arrange
        var transactionDate = DateTime.UtcNow.AddDays(-2);
        var postingDate = DateTime.UtcNow.AddDays(-1);

        // Act
        var transaction = new Transaction(
            "TXN001", "CUST001", 100, "ZAR", TransactionType.Debit, "Date test",
            transactionDate, postingDate, DataSource.CoreBanking,
            TransactionCategory.Shopping, "Merchant", "1234", 900, "REF001");

        // Assert
        transaction.PostingDate.Should().BeOnOrAfter(transaction.TransactionDate);
    }

    [Fact]
    public void Transaction_ShouldHaveUniqueTransactionId()
    {
        // Arrange & Act
        var transaction1 = TestDataGenerator.CreateValidTransaction();
        var transaction2 = TestDataGenerator.CreateValidTransaction();

        // Assert
        transaction1.TransactionId.Should().NotBe(transaction2.TransactionId);
    }

    [Fact]
    public void Transaction_ShouldHaveValidCategory()
    {
        // Arrange & Act
        var transaction = TestDataGenerator.CreateValidTransaction(
            category: TransactionCategory.Groceries);

        // Assert
        transaction.Category.Should().Be(TransactionCategory.Groceries);
        Enum.IsDefined(typeof(TransactionCategory), transaction.Category).Should().BeTrue();
    }

    [Fact]
    public void Transaction_UpdateCategory_ShouldChangeCategory()
    {
        // Arrange
        var transaction = TestDataGenerator.CreateValidTransaction(
            category: TransactionCategory.Uncategorized);

        var originalUpdatedAt = transaction.UpdatedAt;

        // Act
        Thread.Sleep(10); // Ensure timestamp difference
        transaction.UpdateCategory(TransactionCategory.Groceries);

        // Assert
        transaction.Category.Should().Be(TransactionCategory.Groceries);
        transaction.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }
}