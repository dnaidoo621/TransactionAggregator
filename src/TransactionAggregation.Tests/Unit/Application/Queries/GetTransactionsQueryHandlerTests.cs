using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using TransactionAggregation.Application.Interfaces;
using TransactionAggregation.Application.Queries;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Tests.Helpers;
using Xunit;

namespace TransactionAggregation.Tests.Unit.Application.Queries;

/// <summary>
/// Unit tests for GetTransactionsQueryHandler
/// Tests query logic with mocked repository
/// Financial requirement: Verify filtering, pagination, and edge cases
/// </summary>
public class GetTransactionsQueryHandlerTests
{
    private readonly Mock<ITransactionRepository> _mockRepository;
    private readonly Mock<ILogger<GetTransactionsQueryHandler>> _mockLogger;
    private readonly GetTransactionsQueryHandler _handler;

    public GetTransactionsQueryHandlerTests()
    {
        _mockRepository = new Mock<ITransactionRepository>();
        _mockLogger = new Mock<ILogger<GetTransactionsQueryHandler>>();
        _handler = new GetTransactionsQueryHandler(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnPagedTransactions()
    {
        // Arrange
        var customerId = "CUST001";
        var transactions = TestDataGenerator.CreateTransactionList(25, customerId);

        // Mock repository to return all transactions (handler will filter/paginate in-memory)
        _mockRepository
            .Setup(r => r.GetByCustomerIdAsync(
                customerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactions);

        var query = new GetTransactionsQuery(
            customerId,
            null, null, null, null, null, null,
            page: 1,
            pageSize: 10);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(10); // First page of 10
        result.TotalCount.Should().Be(25);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(3);
        result.HasNextPage.Should().BeTrue();
        result.HasPreviousPage.Should().BeFalse();

        // Verify repository was called correctly
        _mockRepository.Verify(r => r.GetByCustomerIdAsync(
            customerId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithFilters_ShouldApplyFiltersInMemory()
    {
        // Arrange
        var customerId = "CUST001";
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow;

        // Create 50 transactions with various categories and dates
        var allTransactions = TestDataGenerator.CreateTransactionList(50, customerId);

        // Mock repository returns all transactions
        _mockRepository
            .Setup(r => r.GetByCustomerIdAsync(
                customerId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(allTransactions);

        var query = new GetTransactionsQuery(
            customerId,
            startDate,
            endDate,
            null, // No category filter for this test
            null,
            null,
            null,
            1,
            10);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();

        // All returned transactions should be within date range
        result.Items.Should().OnlyContain(t =>
            DateTime.Parse(t.TransactionDate.ToString()) >= startDate &&
            DateTime.Parse(t.TransactionDate.ToString()) <= endDate);

        // Verify repository was called (handler does filtering in-memory)
        _mockRepository.Verify(r => r.GetByCustomerIdAsync(
            customerId,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyResult_ShouldReturnEmptyPage()
    {
        // Arrange
        var customerId = "CUST999";

        // Repository returns empty list
        _mockRepository
            .Setup(r => r.GetByCustomerIdAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Transaction>());

        var query = new GetTransactionsQuery(customerId, null, null, null, null, null, null, 1, 10);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
        result.HasNextPage.Should().BeFalse();
        result.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_NullFromRepository_ShouldReturnEmptyPage()
    {
        // Arrange
        var customerId = "CUST999";

        // Repository returns null (edge case)
        _mockRepository
            .Setup(r => r.GetByCustomerIdAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<Transaction>)null);

        var query = new GetTransactionsQuery(customerId, null, null, null, null, null, null, 1, 10);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert - Handler's null guard should handle this gracefully
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Theory]
    [InlineData(1, 10, 25, false, true)]   // First page
    [InlineData(2, 10, 25, true, true)]    // Middle page
    [InlineData(3, 10, 25, true, false)]   // Last page
    [InlineData(1, 50, 25, false, false)]  // Single page (pageSize > totalCount)
    public async Task Handle_ShouldCalculatePaginationCorrectly(
        int page,
        int pageSize,
        int totalCount,
        bool expectedHasPrevious,
        bool expectedHasNext)
    {
        // Arrange
        var customerId = "CUST001";
        var transactions = TestDataGenerator.CreateTransactionList(totalCount, customerId);

        _mockRepository
            .Setup(r => r.GetByCustomerIdAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactions);

        var query = new GetTransactionsQuery(customerId, null, null, null, null, null, null, page, pageSize);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Page.Should().Be(page);
        result.PageSize.Should().Be(pageSize);
        result.TotalCount.Should().Be(totalCount);
        result.HasPreviousPage.Should().Be(expectedHasPrevious);
        result.HasNextPage.Should().Be(expectedHasNext);

        var expectedTotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        result.TotalPages.Should().Be(expectedTotalPages);

        // Verify correct number of items returned
        var expectedItemCount = Math.Min(pageSize, Math.Max(0, totalCount - ((page - 1) * pageSize)));
        result.Items.Should().HaveCount(expectedItemCount);
    }

    [Fact]
    public async Task Handle_ShouldLogQueryExecution()
    {
        // Arrange
        var customerId = "CUST001";
        var transactions = TestDataGenerator.CreateTransactionList(5, customerId);

        _mockRepository
            .Setup(r => r.GetByCustomerIdAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactions);

        var query = new GetTransactionsQuery(customerId, null, null, null, null, null, null, 1, 10);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert - Verify logger was called
        _mockLogger.Verify(
            x => x.Log(
                It.Is<LogLevel>(l => l == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains(customerId)),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
    }


    [Fact]
    public async Task Handle_ShouldOrderByTransactionDateDescending()
    {
        // Arrange
        var customerId = "CUST001";
        var now = DateTime.UtcNow;

        var transactions = new List<Transaction>
        {
            TestDataGenerator.CreateValidTransaction(customerId), // Various dates
            TestDataGenerator.CreateValidTransaction(customerId),
            TestDataGenerator.CreateValidTransaction(customerId),
        };

        _mockRepository
            .Setup(r => r.GetByCustomerIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transactions);

        var query = new GetTransactionsQuery(customerId, null, null, null, null, null, null, 1, 10);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Items.Should().NotBeEmpty();

        // Items should be ordered by TransactionDate descending
        for (int i = 0; i < result.Items.Count - 1; i++)
        {
            var current = DateTime.Parse(result.Items[i].TransactionDate.ToString());
            var next = DateTime.Parse(result.Items[i + 1].TransactionDate.ToString());
            current.Should().BeOnOrAfter(next);
        }
    }
}