using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TransactionAggregation.Domain.Interfaces;
using TransactionAggregation.Application.Services;
using TransactionAggregation.Infrastructure.Configuration;
using TransactionAggregation.Infrastructure.DataSources;
using TransactionAggregation.Infrastructure.Persistence;
using TransactionAggregation.Infrastructure.Repositories;

namespace TransactionAggregation.Infrastructure.DependencyInjection;

/// <summary>
/// Dependency injection configuration for Infrastructure layer
/// Registers database, repositories, and data sources
/// </summary>
public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configuration Options
        services.Configure<MerchantDataConfiguration>(
            configuration.GetSection(MerchantDataConfiguration.SectionName));

        // Database Context
        services.AddDbContext<TransactionDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(TransactionDbContext).Assembly.FullName)));

        // Repositories
        services.AddScoped<ITransactionRepository, TransactionRepository>();

        // Application Services
        services.AddScoped<ICategorizationService, CategorizationService>();

        // Data Source Adapters (registered as IDataSourceAdapter for collection injection)
        services.AddScoped<IDataSourceAdapter, CoreBankingAdapter>();
        services.AddScoped<IDataSourceAdapter, MobileBankingAdapter>();
        services.AddScoped<IDataSourceAdapter, AtmNetworkAdapter>();

        return services;
    }
}