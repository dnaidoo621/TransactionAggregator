using Microsoft.Extensions.Logging;
using TransactionAggregation.Domain.Entities;
using TransactionAggregation.Domain.Enums;
using System.Text.RegularExpressions;

namespace TransactionAggregation.Application.Services;

/// <summary>
/// Implementation of transaction categorization service
/// Uses Merchant Category Codes (MCC) and pattern matching
/// Based on ISO 18245 standard
/// </summary>
public sealed class CategorizationService : ICategorizationService
{
    private readonly ILogger<CategorizationService> _logger;

    // ISO 18245 Merchant Category Code mappings
    private static readonly Dictionary<string, TransactionCategory> MccMappings = new()
    {
        // Groceries & Supermarkets (5411-5499)
        ["5411"] = TransactionCategory.Groceries,  // Grocery Stores, Supermarkets
        ["5422"] = TransactionCategory.Groceries,  // Freezer and Locker Meat Provisioners
        ["5441"] = TransactionCategory.Groceries,  // Candy, Nut, and Confectionery Stores
        ["5451"] = TransactionCategory.Groceries,  // Dairy Products Stores

        // Dining & Restaurants (5812-5814)
        ["5812"] = TransactionCategory.Dining,     // Eating Places, Restaurants
        ["5813"] = TransactionCategory.Dining,     // Drinking Places (Bars, Taverns)
        ["5814"] = TransactionCategory.Dining,     // Fast Food Restaurants

        // Transportation (4111-7549)
        ["4111"] = TransactionCategory.Transportation,  // Local/Suburban Transportation
        ["4121"] = TransactionCategory.Transportation,  // Taxicabs and Limousines
        ["4131"] = TransactionCategory.Transportation,  // Bus Lines
        ["5541"] = TransactionCategory.Transportation,  // Service Stations (fuel)
        ["5542"] = TransactionCategory.Transportation,  // Automated Fuel Dispensers
        ["7511"] = TransactionCategory.Transportation,  // Truck/Utility Trailer Rentals
        ["7523"] = TransactionCategory.Transportation,  // Parking Lots, Garages

        // Entertainment (7832-7999)
        ["7832"] = TransactionCategory.Entertainment,   // Motion Picture Theaters
        ["7841"] = TransactionCategory.Entertainment,   // Video Rental Stores
        ["7922"] = TransactionCategory.Entertainment,   // Theatrical Producers
        ["7929"] = TransactionCategory.Entertainment,   // Bands, Orchestras
        ["7991"] = TransactionCategory.Entertainment,   // Tourist Attractions
        ["7994"] = TransactionCategory.Entertainment,   // Video Game Arcades
        ["7996"] = TransactionCategory.Entertainment,   // Amusement Parks, Circuses
        ["7999"] = TransactionCategory.Entertainment,   // Recreation Services

        // Shopping (5311-5999)
        ["5311"] = TransactionCategory.Shopping,        // Department Stores
        ["5331"] = TransactionCategory.Shopping,        // Variety Stores
        ["5399"] = TransactionCategory.Shopping,        // Misc. General Merchandise
        ["5611"] = TransactionCategory.Shopping,        // Men's/Boy's Clothing
        ["5621"] = TransactionCategory.Shopping,        // Women's Ready-to-Wear
        ["5651"] = TransactionCategory.Shopping,        // Family Clothing Stores
        ["5691"] = TransactionCategory.Shopping,        // Men's/Women's Clothing
        ["5732"] = TransactionCategory.Shopping,        // Electronics Stores
        ["5912"] = TransactionCategory.Shopping,        // Drug Stores, Pharmacies
        ["5999"] = TransactionCategory.Shopping,        // Miscellaneous Retail

        // Bills & Utilities (4812-4900)
        ["4812"] = TransactionCategory.BillsAndUtilities,  // Telecom Equipment/Sales
        ["4814"] = TransactionCategory.BillsAndUtilities,  // Telecom Services
        ["4899"] = TransactionCategory.BillsAndUtilities,  // Cable/Satellite TV
        ["4900"] = TransactionCategory.BillsAndUtilities,  // Utilities

        // Healthcare (5912-8099)
        ["5912"] = TransactionCategory.Healthcare,      // Drug Stores, Pharmacies
        ["5975"] = TransactionCategory.Healthcare,      // Hearing Aids
        ["5976"] = TransactionCategory.Healthcare,      // Orthopedic Goods
        ["8011"] = TransactionCategory.Healthcare,      // Doctors
        ["8021"] = TransactionCategory.Healthcare,      // Dentists
        ["8031"] = TransactionCategory.Healthcare,      // Osteopaths
        ["8041"] = TransactionCategory.Healthcare,      // Chiropractors
        ["8042"] = TransactionCategory.Healthcare,      // Optometrists
        ["8043"] = TransactionCategory.Healthcare,      // Opticians
        ["8049"] = TransactionCategory.Healthcare,      // Chiropodists, Podiatrists
        ["8050"] = TransactionCategory.Healthcare,      // Nursing/Personal Care
        ["8062"] = TransactionCategory.Healthcare,      // Hospitals
        ["8071"] = TransactionCategory.Healthcare,      // Medical/Dental Labs

        // Travel (3000-4789)
        ["3000"] = TransactionCategory.Travel,          // Airlines
        ["3351"] = TransactionCategory.Travel,          // Car Rental Agencies
        ["4511"] = TransactionCategory.Travel,          // Airlines, Air Carriers
        ["4722"] = TransactionCategory.Travel,          // Travel Agencies
        ["7011"] = TransactionCategory.Travel,          // Lodging (Hotels, Motels)

        // Education (8211-8299)
        ["8211"] = TransactionCategory.Education,       // Elementary/Secondary Schools
        ["8220"] = TransactionCategory.Education,       // Colleges, Universities
        ["8241"] = TransactionCategory.Education,       // Correspondence Schools
        ["8244"] = TransactionCategory.Education,       // Business/Secretarial Schools
        ["8249"] = TransactionCategory.Education,       // Vocational/Trade Schools
        ["8299"] = TransactionCategory.Education,       // Educational Services
    };

    // Description pattern matching for South African merchants
    private static readonly List<(Regex Pattern, TransactionCategory Category)> DescriptionPatterns = new()
    {
        // South African grocery chains
        (new Regex(@"\b(woolworths|pick\s*n\s*pay|checkers|spar|shoprite|food\s*lover|makro)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Groceries),

        // Dining establishments
        (new Regex(@"\b(restaurant|cafe|coffee|nando|steers|wimpy|kfc|mcdonald|burger\s*king|debonairs|roman.*pizza)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Dining),

        // Transportation
        (new Regex(@"\b(uber|bolt|taxi|fuel|petrol|bp|shell|engen|sasol|caltex|total|parking|e-toll|toll|garage)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Transportation),

        // Entertainment
        (new Regex(@"\b(cinema|movie|ster\s*kinekor|nu\s*metro|netflix|showmax|spotify|dstv|apple\s*music|gaming|gym|virgin\s*active|planet\s*fitness)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Entertainment),

        // Shopping (South African retailers)
        (new Regex(@"\b(takealot|superbalist|mr\s*price|edgars|truworths|foschini|ackermans|pep|jet|game|makro|builders|cashbuild)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Shopping),

        // Bills & Utilities
        (new Regex(@"\b(electricity|eskom|water|municipal|city\s*power|insurance|vodacom|mtn|cell\s*c|telkom|rain|internet|fibre|dstv|openserve)\b", RegexOptions.IgnoreCase),
         TransactionCategory.BillsAndUtilities),

        // Healthcare
        (new Regex(@"\b(pharmacy|clicks|dis-chem|clinic|hospital|mediclinic|netcare|doctor|dr\.|dentist|medical|health|optometrist)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Healthcare),

        // Travel
        (new Regex(@"\b(hotel|lodge|resort|airbnb|booking|flight|airline|kulula|mango|safair|travelstart|car\s*rental|avis|europcar|hertz)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Travel),

        // Education
        (new Regex(@"\b(school|university|college|uct|wits|stellenbosch|tuition|academy|tuks|nmmu|uj|study|textbook|student)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Education),

        // Income
        (new Regex(@"\b(salary|wage|payroll|bonus|commission|refund|interest\s*earned|dividend|cashback)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Income),

        // Transfers
        (new Regex(@"\b(transfer|payment\s*to|payment\s*from|from\s*account|to\s*account|instant\s*money|send\s*imali)\b", RegexOptions.IgnoreCase),
         TransactionCategory.Transfers),
    };

    public CategorizationService(ILogger<CategorizationService> logger)
    {
        _logger = logger;
    }

    public Task<Transaction> CategorizeTransactionAsync(
        Transaction transaction,
        CancellationToken cancellationToken = default)
    {
        var category = DetermineCategory(
            transaction.MerchantName,
            transaction.MerchantCode,
            transaction.Description);

        transaction.UpdateCategory(category);

        _logger.LogDebug(
            "Categorized transaction {TransactionId} as {Category}",
            transaction.TransactionId,
            category);

        return Task.FromResult(transaction);
    }

    public async Task<IEnumerable<Transaction>> CategorizeTransactionsAsync(
        IEnumerable<Transaction> transactions,
        CancellationToken cancellationToken = default)
    {
        var transactionsList = transactions.ToList();

        _logger.LogInformation(
            "Categorizing {Count} transactions",
            transactionsList.Count);

        var categorized = new List<Transaction>();

        foreach (var transaction in transactionsList)
        {
            var result = await CategorizeTransactionAsync(transaction, cancellationToken);
            categorized.Add(result);
        }

        var categorizedCount = categorized.Count(t =>
            t.Category != TransactionCategory.Uncategorized);

        _logger.LogInformation(
            "Successfully categorized {Categorized} out of {Total} transactions",
            categorizedCount,
            transactionsList.Count);

        return categorized;
    }

    public TransactionCategory DetermineCategory(
        string? merchantName,
        string? merchantCode,
        string description)
    {
        // Priority 1: Merchant Category Code (MCC) - most reliable
        if (!string.IsNullOrWhiteSpace(merchantCode) &&
            MccMappings.TryGetValue(merchantCode, out var mccCategory))
        {
            _logger.LogTrace(
                "Matched MCC {MerchantCode} to category {Category}",
                merchantCode,
                mccCategory);
            return mccCategory;
        }

        // Priority 2: Merchant Name patterns
        if (!string.IsNullOrWhiteSpace(merchantName))
        {
            foreach (var (pattern, category) in DescriptionPatterns)
            {
                if (pattern.IsMatch(merchantName))
                {
                    _logger.LogTrace(
                        "Matched merchant name '{MerchantName}' to category {Category}",
                        merchantName,
                        category);
                    return category;
                }
            }
        }

        // Priority 3: Description patterns
        foreach (var (pattern, category) in DescriptionPatterns)
        {
            if (pattern.IsMatch(description))
            {
                _logger.LogTrace(
                    "Matched description '{Description}' to category {Category}",
                    description,
                    category);
                return category;
            }
        }

        _logger.LogTrace(
            "Could not categorize transaction with merchant '{MerchantName}', MCC '{MerchantCode}', description '{Description}'",
            merchantName,
            merchantCode,
            description);

        return TransactionCategory.Uncategorized;
    }
}