using Microsoft.EntityFrameworkCore;
using TransactionAggregation.Infrastructure.Persistence;

namespace TransactionAggregation.Tests.Helpers;

/// <summary>
/// Factory for creating in-memory database contexts for testing
/// Provides isolated database for each test
/// </summary>
public static class InMemoryDbContextFactory
{
    public static TransactionDbContext Create(string databaseName)
    {
        var options = new DbContextOptionsBuilder<TransactionDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var context = new TransactionDbContext(options);

        // Ensure database is created
        context.Database.EnsureCreated();

        return context;
    }

    public static void Destroy(TransactionDbContext context)
    {
        context.Database.EnsureDeleted();
        context.Dispose();
    }
}