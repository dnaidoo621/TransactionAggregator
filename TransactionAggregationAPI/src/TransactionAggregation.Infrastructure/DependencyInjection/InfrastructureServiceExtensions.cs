using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TransactionAggregation.Application.Services;
using TransactionAggregation.Domain.Interfaces;
using TransactionAggregation.Infrastructure.DataSources;
using TransactionAggregation.Infrastructure.Persistence;
using TransactionAggregation.Infrastructure.Repositories;

namespace TransactionAggregation.Infrastructure.DependencyInjection;

/// <summary>
/// Extension methods for registering infrastructure services
/// </summary>
public static class InfrastructureServiceExtensions
{
    /// <summary>
    /// Registers all infrastructure services with DI container
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register PostgreSQL DbContext
        services.AddDbContext<TransactionDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                // Enable retry on failure (resilience)
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null);

                // Command timeout (30 seconds)
                npgsqlOptions.CommandTimeout(30);

                // Migration assembly
                npgsqlOptions.MigrationsAssembly("TransactionAggregation.Infrastructure");
            });

            // Enable sensitive data logging in development only
            var enableSensitiveLogging = configuration
               .GetSection("Logging:EnableSensitiveDataLogging")
               .Get<bool>();

            if (enableSensitiveLogging)
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }
        });

        // Register repository
        services.AddScoped<ITransactionRepository, TransactionRepository>();

        // Register data source adapters
        services.AddScoped<IDataSourceAdapter, CoreBankingAdapter>();
        services.AddScoped<IDataSourceAdapter, MobileBankingAdapter>();
        services.AddScoped<IDataSourceAdapter, AtmNetworkAdapter>();

        // Register categorization service
        services.AddScoped<ICategorizationService, CategorizationService>();

        return services;
    }
}