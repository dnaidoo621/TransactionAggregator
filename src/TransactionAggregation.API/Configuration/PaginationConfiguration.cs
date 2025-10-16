namespace TransactionAggregation.API.Configuration;

/// <summary>
/// Configuration for pagination defaults
/// Loaded from appsettings.json
/// </summary>
public sealed class PaginationConfiguration
{
    public const string SectionName = "Pagination";

    public int DefaultPageSize { get; set; } = 50;
    public int MaxPageSize { get; set; } = 100;
    public int MinPageSize { get; set; } = 1;
}
