using FluentValidation;
using System.Net;
using System.Text.Json;

namespace TransactionAggregation.API.Middleware;

/// <summary>
/// Global exception handling middleware
/// Financial System Requirement: Never expose internal errors to clients
/// Security: Prevents information leakage through error messages
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.TraceIdentifier;
        var userId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "anonymous";

        _logger.LogError(
            exception,
            "Unhandled exception - CorrelationId: {CorrelationId}, UserId: {UserId}, Path: {Path}, Method: {Method}",
            correlationId,
            userId,
            context.Request.Path,
            context.Request.Method);

        var (statusCode, message, errorCode) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                FormatValidationErrors(validationEx),
                "VALIDATION_ERROR"
            ),
            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                "Unauthorized access",
                "UNAUTHORIZED"
            ),
            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                "Resource not found",
                "NOT_FOUND"
            ),
            ArgumentException argEx => (
                HttpStatusCode.BadRequest,
                argEx.Message,
                "INVALID_ARGUMENT"
            ),
            InvalidOperationException => (
                HttpStatusCode.BadRequest,
                "Invalid operation",
                "INVALID_OPERATION"
            ),
            TimeoutException => (
                HttpStatusCode.RequestTimeout,
                "The request timed out. Please try again.",
                "TIMEOUT"
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                _environment.IsDevelopment()
                    ? exception.Message
                    : $"An error occurred processing your request. Please contact support with correlation ID: {correlationId}",
                "INTERNAL_ERROR"
            )
        };

        var response = new ErrorResponse
        {
            StatusCode = (int)statusCode,
            ErrorCode = errorCode,
            Message = message,
            CorrelationId = correlationId,
            Timestamp = DateTime.UtcNow,
            Path = context.Request.Path
        };

        // Add stack trace in development only (NEVER in production)
        if (_environment.IsDevelopment() && statusCode == HttpStatusCode.InternalServerError)
        {
            response.Details = exception.StackTrace;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _environment.IsDevelopment()
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }

    private string FormatValidationErrors(ValidationException validationException)
    {
        var errors = validationException.Errors
            .Select(e => $"{e.PropertyName}: {e.ErrorMessage}");

        return string.Join("; ", errors);
    }
}

/// <summary>
/// Standard error response structure
/// </summary>
public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string ErrorCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Path { get; set; } = string.Empty;
    public string? Details { get; set; }
}