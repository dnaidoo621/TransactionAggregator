namespace TransactionAggregation.API.Configuration;

/// <summary>
/// JWT authentication configuration
/// In production, SecretKey would be stored in Azure Key Vault / AWS Secrets Manager
/// </summary>
public class JwtSettings
{
    /// <summary>
    /// Secret key for signing tokens (must be at least 256 bits for HS256)
    /// PRODUCTION: Store in secure vault, not appsettings.json
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// Token issuer (who created the token)
    /// </summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Token audience (who the token is intended for)
    /// </summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Access token expiration in minutes (recommended: 15-30 minutes)
    /// </summary>
    public int AccessTokenExpirationMinutes { get; set; } = 15;

    /// <summary>
    /// Refresh token expiration in days (recommended: 7-30 days)
    /// </summary>
    public int RefreshTokenExpirationDays { get; set; } = 7;

    /// <summary>
    /// Validate token issuer (recommended: true in production)
    /// </summary>
    public bool ValidateIssuer { get; set; } = true;

    /// <summary>
    /// Validate token audience (recommended: true in production)
    /// </summary>
    public bool ValidateAudience { get; set; } = true;

    /// <summary>
    /// Validate token lifetime (recommended: true - always validate expiry)
    /// </summary>
    public bool ValidateLifetime { get; set; } = true;

    /// <summary>
    /// Validate signing key (recommended: true - always validate signature)
    /// </summary>
    public bool ValidateIssuerSigningKey { get; set; } = true;

    /// <summary>
    /// Clock skew tolerance for token expiration (default: 5 minutes)
    /// Set to Zero for strict expiration enforcement
    /// </summary>
    public TimeSpan ClockSkew { get; set; } = TimeSpan.Zero;
}