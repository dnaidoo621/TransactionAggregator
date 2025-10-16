namespace TransactionAggregation.Infrastructure.Configuration;

/// <summary>
/// Configuration for merchant data used in data source simulators
/// Loaded from appsettings.json
/// </summary>
public sealed class MerchantDataConfiguration
{
    public const string SectionName = "MerchantData";

    public List<MerchantInfo> CoreBankingMerchants { get; set; } = new();
    public List<MerchantInfo> MobileBankingMerchants { get; set; } = new();
    public List<MerchantInfo> AtmNetworkMerchants { get; set; } = new();
}

public sealed class MerchantInfo
{
    public string Name { get; set; } = string.Empty;
    public string MerchantCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
