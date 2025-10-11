using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TransactionAggregation.API.Models;
using TransactionAggregation.API.Services;

namespace TransactionAggregation.API.Controllers;

/// <summary>
/// Authentication endpoints for JWT token generation
/// This is a simplified auth service for demonstration purposes
/// 
/// Production Integration Options:
/// - LDAP/Active Directory
/// - OAuth 2.0 / OpenID Connect (Auth0, Okta, Keycloak)
/// - SAML 2.0
/// - Azure AD / Entra ID
/// - Custom database with bcrypt/argon2 hashed passwords
/// </summary>
[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IJwtTokenService _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IJwtTokenService tokenService,
        ILogger<AuthController> logger)
    {
        _tokenService = tokenService;
        _logger = logger;
    }

    /// <summary>
    /// Login endpoint - generates JWT access token
    /// </summary>
    /// <remarks>
    /// Demo credentials for testing:
    /// 
    /// **Developer Account:**
    /// - Username: `john.developer`
    /// - Password: `Demo@2025`
    /// - Permissions: Full transaction access
    /// 
    /// **Admin Account:**
    /// - Username: `jane.admin`
    /// - Password: `Demo@2025`
    /// - Permissions: Full system access
    /// 
    /// **Analyst Account:**
    /// - Username: `bob.analyst`
    /// - Password: `Demo@2025`
    /// - Permissions: Read-only access
    /// </remarks>
    /// <param name="request">Login credentials</param>
    /// <returns>JWT access token and user information</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new ErrorResponse
            {
                StatusCode = 400,
                ErrorCode = "INVALID_INPUT",
                Message = "Username and password are required",
                Timestamp = DateTime.UtcNow,
                Path = Request.Path
            });
        }

        _logger.LogInformation(
            "Login attempt for user: {Username} from IP: {IpAddress}",
            request.Username,
            HttpContext.Connection.RemoteIpAddress);

        // Authenticate user
        var user = AuthenticateUser(request.Username, request.Password);

        if (user == null)
        {
            _logger.LogWarning(
                "Failed login attempt for user: {Username} from IP: {IpAddress}",
                request.Username,
                HttpContext.Connection.RemoteIpAddress);

            return Unauthorized(new ErrorResponse
            {
                StatusCode = 401,
                ErrorCode = "INVALID_CREDENTIALS",
                Message = "Invalid username or password",
                Timestamp = DateTime.UtcNow,
                Path = Request.Path
            });
        }

        // Generate tokens
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        _logger.LogInformation(
            "User {UserId} ({Email}) logged in successfully from IP: {IpAddress}",
            user.UserId,
            user.Email,
            HttpContext.Connection.RemoteIpAddress);

        return Ok(new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 900, // 15 minutes in seconds
            TokenType = "Bearer",
            User = new UserInfoResponse
            {
                UserId = user.UserId,
                Email = user.Email,
                FullName = user.FullName,
                Department = user.Department,
                Roles = user.Roles,
                Permissions = user.Permissions
            }
        });
    }

    /// <summary>
    /// Get available test users and credentials (development only)
    /// </summary>
    /// <returns>List of demo users with their roles and permissions</returns>
    [HttpGet("test-users")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetTestUsers()
    {
        var testUsers = new
        {
            message = "Demo users for testing the API. All users have the same password: Demo@2025",
            users = new[]
            {
                new
                {
                    username = "john.developer",
                    password = "Demo@2025",
                    role = "Developer",
                    department = "Engineering",
                    permissions = new[] { "transactions.read", "transactions.refresh", "transactions.write" },
                    description = "Full access to transaction operations"
                },
                new
                {
                    username = "jane.admin",
                    password = "Demo@2025",
                    role = "Admin",
                    department = "IT Operations",
                    permissions = new[] { "transactions.*", "admin.*", "users.*", "system.*" },
                    description = "Full system administrator access"
                },
                new
                {
                    username = "bob.analyst",
                    password = "Demo@2025",
                    role = "Analyst",
                    department = "Finance",
                    permissions = new[] { "transactions.read", "reports.read" },
                    description = "Read-only access for financial analysis"
                }
            }
        };

        return Ok(testUsers);
    }

    /// <summary>
    /// Get current authenticated user information from JWT token
    /// </summary>
    /// <returns>Current user's profile and permissions</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserInfoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetCurrentUser()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;

        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                    ?? User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)?.Value;

        var fullName = User.FindFirst("full_name")?.Value ?? string.Empty;
        var department = User.FindFirst("department")?.Value ?? string.Empty;

        var roles = User.FindAll(System.Security.Claims.ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        var permissions = User.FindAll("permission")
            .Select(c => c.Value)
            .ToList();

        var response = new UserInfoResponse
        {
            UserId = userId ?? string.Empty,
            Email = email ?? string.Empty,
            FullName = fullName,
            Department = department,
            Roles = roles,
            Permissions = permissions
        };

        _logger.LogDebug(
            "User {UserId} retrieved their profile information",
            userId);

        return Ok(response);
    }

    /// <summary>
    /// Validate JWT token (useful for token verification)
    /// </summary>
    /// <returns>Token validation result</returns>
    [HttpGet("validate")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult ValidateToken()
    {
        var tokenExpiry = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Exp)?.Value;

        long expiryUnix = 0;
        if (long.TryParse(tokenExpiry, out var exp))
        {
            expiryUnix = exp;
        }

        var expiryDateTime = DateTimeOffset.FromUnixTimeSeconds(expiryUnix).UtcDateTime;
        var timeRemaining = expiryDateTime - DateTime.UtcNow;

        return Ok(new
        {
            valid = true,
            expiresAt = expiryDateTime,
            timeRemainingSeconds = (int)timeRemaining.TotalSeconds,
            userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        });
    }

    /// <summary>
    /// Simulated user authentication (demonstration purposes only)
    /// 
    /// Production Implementation:
    /// - Integrate with LDAP/Active Directory for corporate users
    /// - Use OAuth 2.0 providers (Azure AD, Auth0, Okta, Keycloak)
    /// - Database with bcrypt/argon2 hashed passwords
    /// - Multi-factor authentication (MFA)
    /// - Account lockout after failed attempts
    /// - Password complexity requirements
    /// - Session management
    /// </summary>
    private UserContext? AuthenticateUser(string username, string password)
    {
        // Demo users for testing
        // NEVER hardcode credentials in production!
        var testUsers = new Dictionary<string, UserContext>(StringComparer.OrdinalIgnoreCase)
        {
            ["john.developer"] = new UserContext
            {
                UserId = "USR001",
                Email = "john.developer@financialapp.local",
                FullName = "John Developer",
                Department = "Engineering",
                Roles = new List<string> { "Developer", "TransactionAnalyst" },
                Permissions = new List<string>
                {
                    "transactions.read",
                    "transactions.refresh",
                    "transactions.write",
                    "reports.read"
                }
            },
            ["jane.admin"] = new UserContext
            {
                UserId = "USR002",
                Email = "jane.admin@financialapp.local",
                FullName = "Jane Administrator",
                Department = "IT Operations",
                Roles = new List<string> { "Admin", "SuperUser" },
                Permissions = new List<string>
                {
                    "transactions.*",
                    "admin.*",
                    "users.*",
                    "system.*",
                    "reports.*"
                }
            },
            ["bob.analyst"] = new UserContext
            {
                UserId = "USR003",
                Email = "bob.analyst@financialapp.local",
                FullName = "Bob Financial Analyst",
                Department = "Finance",
                Roles = new List<string> { "Analyst", "Viewer" },
                Permissions = new List<string>
                {
                    "transactions.read",
                    "reports.read"
                }
            }
        };

        // Simple password check (DEMO ONLY - never use plaintext passwords!)
        // Production: Use bcrypt, argon2, PBKDF2, or integrate with identity provider
        if (password == "Demo@2025" && testUsers.TryGetValue(username, out var user))
        {
            return user;
        }

        return null;
    }
}

// ============================================================================
// Request/Response DTOs
// ============================================================================

/// <summary>
/// Login request model
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// Username or email
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// User password
    /// </summary>
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Login response with JWT token
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// JWT access token (use in Authorization header as "Bearer {token}")
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Refresh token for obtaining new access tokens
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Token expiration time in seconds
    /// </summary>
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Token type (always "Bearer" for JWT)
    /// </summary>
    public string TokenType { get; set; } = string.Empty;

    /// <summary>
    /// Authenticated user information
    /// </summary>
    public UserInfoResponse User { get; set; } = null!;
}

/// <summary>
/// User information response
/// </summary>
public class UserInfoResponse
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
}

/// <summary>
/// Standard error response
/// </summary>
public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string ErrorCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Path { get; set; } = string.Empty;
    public string? Details { get; set; }
}