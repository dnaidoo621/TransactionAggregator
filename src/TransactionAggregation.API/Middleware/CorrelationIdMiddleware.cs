namespace TransactionAggregation.API.Middleware;

/// <summary>
/// Middleware to add correlation ID to all requests for distributed tracing
/// Critical for financial systems: Every request must be traceable across services
/// Compliance: Required for audit trails (PCI-DSS, SOX, GDPR)
/// </summary>
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private const string CorrelationIdHeader = "X-Correlation-ID";

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ILogger<CorrelationIdMiddleware> logger)
    {
        // Extract correlation ID from request header or generate new one
        var correlationId = context.Request.Headers[CorrelationIdHeader].FirstOrDefault()
                            ?? Guid.NewGuid().ToString();

        // Set as trace identifier for logging
        context.TraceIdentifier = correlationId;

        // Add to response headers so client can track the request
        context.Response.Headers.TryAdd(CorrelationIdHeader, correlationId);

        // Add to structured logging context (appears in all logs for this request)
        using (logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId,
            ["RequestPath"] = context.Request.Path.Value ?? string.Empty,
            ["RequestMethod"] = context.Request.Method,
            ["ClientIp"] = context.Connection.RemoteIpAddress?.ToString() ?? "unknown"
        }))
        {
            logger.LogDebug(
                "Request started: {Method} {Path} - CorrelationId: {CorrelationId}",
                context.Request.Method,
                context.Request.Path,
                correlationId);

            var startTime = DateTime.UtcNow;

            await _next(context);

            var duration = DateTime.UtcNow - startTime;

            logger.LogDebug(
                "Request completed: {Method} {Path} - Status: {StatusCode}, Duration: {Duration}ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                duration.TotalMilliseconds);
        }
    }
}