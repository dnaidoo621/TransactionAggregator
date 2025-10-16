namespace TransactionAggregation.API.Configuration;

/// <summary>
/// Configuration for demo/test users
/// Loaded from appsettings.json
/// </summary>
public sealed class DemoUsersConfiguration
{
    public const string SectionName = "DemoUsers";

    public bool Enabled { get; set; } = false;
    public string Password { get; set; } = string.Empty;
    public List<DemoUser> Users { get; set; } = new();
}

public sealed class DemoUser
{
    public string Username { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
    public List<string> Permissions { get; set; } = new();
}
