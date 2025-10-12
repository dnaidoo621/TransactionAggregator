using System.Diagnostics;

namespace TransactionAggregation.API.Middleware;

/// <summary>
/// Middleware to log detailed request/response information
/// Financial Compliance: Complete audit trail of all API activity
/// Regulations: Required for PCI-DSS, SOX, GDPR, Basel III
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        // Extract user info if authenticated
        var userId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "anonymous";
        var userEmail = context.User?.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "anonymous";

        // Log incoming request
        _logger.LogInformation(
            "→ Incoming Request: {Method} {Path}{QueryString} | User: {UserId} ({Email}) | IP: {IpAddress} | User-Agent: {UserAgent}",
            context.Request.Method,
            context.Request.Path,
            context.Request.QueryString,
            userId,
            userEmail,
            context.Connection.RemoteIpAddress,
            context.Request.Headers["User-Agent"].ToString());

        // Register callback to add header BEFORE response starts
        context.Response.OnStarting(() =>
        {
            var elapsed = stopwatch.ElapsedMilliseconds;

            // Safely add header only if not already present
            if (!context.Response.Headers.ContainsKey("X-Process-Time"))
            {
                context.Response.Headers.TryAdd("X-Process-Time", $"{elapsed}ms");
            }

            return Task.CompletedTask;
        });

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            // Determine log level based on status code
            var logLevel = context.Response.StatusCode >= 500
                ? LogLevel.Error
                : context.Response.StatusCode >= 400
                    ? LogLevel.Warning
                    : LogLevel.Information;

            // Log completed request with performance metrics
            _logger.Log(
                logLevel,
                "← Completed Request: {Method} {Path} | Status: {StatusCode} | Duration: {Duration}ms | User: {UserId}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                userId);
        }
    }
}