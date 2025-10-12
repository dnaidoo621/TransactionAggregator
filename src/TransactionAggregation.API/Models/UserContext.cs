namespace TransactionAggregation.API.Models;

/// <summary>
/// Represents an authenticated user's context extracted from JWT claims
/// Used throughout the application for authorization and audit logging
/// </summary>
public class UserContext
{
    /// <summary>
    /// Unique user identifier (employee ID, UUID, etc.)
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// User's email address
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's full name
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// User's department/business unit
    /// </summary>
    public string Department { get; set; } = string.Empty;

    /// <summary>
    /// Roles assigned to the user (e.g., Admin, Developer, Analyst)
    /// </summary>
    public List<string> Roles { get; set; } = new();

    /// <summary>
    /// Fine-grained permissions (e.g., transactions.read, transactions.write)
    /// </summary>
    public List<string> Permissions { get; set; } = new();

    /// <summary>
    /// Check if user has a specific role
    /// </summary>
    public bool IsInRole(string role) =>
        Roles.Contains(role, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Check if user has a specific permission
    /// </summary>
    public bool HasPermission(string permission) =>
        Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Check if user has any of the specified permissions
    /// </summary>
    public bool HasAnyPermission(params string[] permissions) =>
        permissions.Any(p => HasPermission(p));

    /// <summary>
    /// Check if user has all of the specified permissions
    /// </summary>
    public bool HasAllPermissions(params string[] permissions) =>
        permissions.All(p => HasPermission(p));
}