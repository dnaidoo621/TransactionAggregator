using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace TransactionAggregation.Application.Behaviours;

/// <summary>
/// MediatR pipeline behaviour for performance monitoring
/// Logs warnings for slow operations
/// </summary>
public sealed class PerformanceBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<PerformanceBehaviour<TRequest, TResponse>> _logger;
    private readonly Stopwatch _timer;

    // Performance thresholds (configurable in production)
    private const long WarningThresholdMs = 500;
    private const long ErrorThresholdMs = 2000;

    public PerformanceBehaviour(ILogger<PerformanceBehaviour<TRequest, TResponse>> logger)
    {
        _logger = logger;
        _timer = new Stopwatch();
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        _timer.Start();

        var response = await next();

        _timer.Stop();

        var elapsedMilliseconds = _timer.ElapsedMilliseconds;
        var requestName = typeof(TRequest).Name;

        if (elapsedMilliseconds > ErrorThresholdMs)
        {
            _logger.LogError(
                "Long Running Request: {RequestName} took {ElapsedMilliseconds}ms - " +
                "EXCEEDS ERROR THRESHOLD ({ErrorThreshold}ms) - Request: {@Request}",
                requestName,
                elapsedMilliseconds,
                ErrorThresholdMs,
                request);
        }
        else if (elapsedMilliseconds > WarningThresholdMs)
        {
            _logger.LogWarning(
                "Long Running Request: {RequestName} took {ElapsedMilliseconds}ms - " +
                "EXCEEDS WARNING THRESHOLD ({WarningThreshold}ms) - Request: {@Request}",
                requestName,
                elapsedMilliseconds,
                WarningThresholdMs,
                request);
        }
        else
        {
            _logger.LogTrace(
                "{RequestName} completed in {ElapsedMilliseconds}ms",
                requestName,
                elapsedMilliseconds);
        }

        return response;
    }
}