using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace TransactionAggregation.Application.Behaviours;

/// <summary>
/// MediatR pipeline behaviour that automatically runs FluentValidation validators
/// Executes BEFORE the handler runs
/// </summary>
public sealed class ValidationBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    private readonly ILogger<ValidationBehaviour<TRequest, TResponse>> _logger;

    public ValidationBehaviour(
        IEnumerable<IValidator<TRequest>> validators,
        ILogger<ValidationBehaviour<TRequest, TResponse>> logger)
    {
        _validators = validators;
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        if (!_validators.Any())
        {
            _logger.LogTrace("No validators found for {RequestName}", requestName);
            return await next();
        }

        _logger.LogDebug(
            "Validating {RequestName} with {ValidatorCount} validator(s)",
            requestName,
            _validators.Count());

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Any())
        {
            _logger.LogWarning(
                "Validation failed for {RequestName} with {FailureCount} error(s)",
                requestName,
                failures.Count);

            throw new ValidationException(failures);
        }

        _logger.LogDebug("Validation succeeded for {RequestName}", requestName);

        return await next();
    }
}