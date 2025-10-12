using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TransactionAggregation.Infrastructure.Persistence;

/// <summary>
/// Design-time factory for creating TransactionDbContext
/// Used by EF Core tools (migrations, scaffolding) at design time
/// </summary>
public class TransactionDbContextFactory : IDesignTimeDbContextFactory<TransactionDbContext>
{
    public TransactionDbContext CreateDbContext(string[] args)
    {
        // Build configuration to read connection string
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: false)
            .Build();

        // Create DbContext options
        var optionsBuilder = new DbContextOptionsBuilder<TransactionDbContext>();

        // Get connection string
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' not found in appsettings.json. " +
                $"Please ensure appsettings.json exists in: {Directory.GetCurrentDirectory()}");
        }

        // Configure PostgreSQL
        optionsBuilder.UseNpgsql(connectionString, npgsqlOptions =>
        {
            npgsqlOptions.MigrationsAssembly("TransactionAggregation.Infrastructure");
        });

        return new TransactionDbContext(optionsBuilder.Options);
    }
}