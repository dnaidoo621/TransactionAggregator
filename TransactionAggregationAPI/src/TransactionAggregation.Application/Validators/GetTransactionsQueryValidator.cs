using FluentValidation;
using TransactionAggregation.Application.Queries;

namespace TransactionAggregation.Application.Validators;

/// <summary>
/// Validates GetTransactionsQuery inputs
/// Runs BEFORE the handler executes
/// </summary>
public sealed class GetTransactionsQueryValidator : AbstractValidator<GetTransactionsQuery>
{
    public GetTransactionsQueryValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Customer ID is required")
            .MaximumLength(50)
            .WithMessage("Customer ID cannot exceed 50 characters")
            .Matches("^[A-Z0-9]+$")
            .WithMessage("Customer ID must contain only uppercase letters and numbers");

        RuleFor(x => x.StartDate)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Start date cannot be in the future")
            .When(x => x.StartDate.HasValue);

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("End date must be after start date")
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("End date cannot be in the future")
            .When(x => x.EndDate.HasValue && x.StartDate.HasValue);

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 1000)
            .WithMessage("Page size must be between 1 and 1000");

        RuleFor(x => x.MinAmount)
            .GreaterThan(0)
            .WithMessage("Minimum amount must be greater than 0")
            .When(x => x.MinAmount.HasValue);

        RuleFor(x => x.MaxAmount)
            .GreaterThan(x => x.MinAmount)
            .WithMessage("Maximum amount must be greater than minimum amount")
            .When(x => x.MaxAmount.HasValue && x.MinAmount.HasValue);
    }
}