using System.Security.Claims;
using TransactionAggregation.API.Models;

namespace TransactionAggregation.API.Services;

/// <summary>
/// Service for generating and validating JWT tokens
/// In production microservices, this would be a separate Identity Service
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Generate an access token for a user
    /// </summary>
    string GenerateAccessToken(UserContext user);

    /// <summary>
    /// Generate a refresh token (opaque token stored in database)
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// Validate a token and extract claims principal
    /// </summary>
    ClaimsPrincipal? ValidateToken(string token);

    /// <summary>
    /// Extract user context from claims principal
    /// </summary>
    UserContext? GetUserContextFromPrincipal(ClaimsPrincipal principal);
}