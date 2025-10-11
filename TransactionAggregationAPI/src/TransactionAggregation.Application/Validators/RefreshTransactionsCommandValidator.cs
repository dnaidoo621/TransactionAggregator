using FluentValidation;
using TransactionAggregation.Application.Commands;

namespace TransactionAggregation.Application.Validators;

public sealed class RefreshTransactionsCommandValidator : AbstractValidator<RefreshTransactionsCommand>
{
    public RefreshTransactionsCommandValidator()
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

        // Business rule: Don't allow refresh windows > 1 year to prevent overload
        RuleFor(x => x)
            .Must(x => !x.StartDate.HasValue || !x.EndDate.HasValue ||
                      (x.EndDate.Value - x.StartDate.Value).TotalDays <= 365)
            .WithMessage("Date range cannot exceed 1 year")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
    }
}