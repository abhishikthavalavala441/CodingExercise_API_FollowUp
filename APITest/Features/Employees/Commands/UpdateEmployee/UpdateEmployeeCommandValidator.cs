using FluentValidation;

namespace APITest.Features.Employees.UpdateEmployee;

// Validates the UpdateEmployeeCommand before the handler runs.
// The ValidationBehavior pipeline picks this up automatically.
public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        // Route ID must be a positive number
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Employee ID must be a positive number.");

        // Employee data wrapper must be present
        RuleFor(x => x.Employee)
            .NotNull().WithMessage("Employee data is required.");

        // Only run field-level rules when the wrapper is not null
        When(x => x.Employee != null, () =>
        {
            // Name: required, letters and spaces only, max 100 characters
            RuleFor(x => x.Employee.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.")
                .Matches(@"^[a-zA-Z\s]+$")
                    .WithMessage("Name can only contain letters and spaces. No numbers or special characters allowed.");

            // Email: required and must follow name@domain.tld format (e.g. user@example.com)
            RuleFor(x => x.Employee.Email)
                .NotEmpty().WithMessage("Email is required.")
                .Matches(@"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$")
                    .WithMessage("Email must be in a valid format (e.g. name@example.com).");

            // Hours: must be 0–168 (max hours in a week)
            RuleFor(x => x.Employee.Hours)
                .GreaterThanOrEqualTo(0).WithMessage("Hours cannot be negative.")
                .LessThanOrEqualTo(168).WithMessage("Hours cannot exceed 168 (total hours in a week).");

            // Rate: must be a non-negative value, capped at 10,000
            RuleFor(x => x.Employee.Rate)
                .GreaterThanOrEqualTo(0).WithMessage("Pay rate cannot be negative.")
                .LessThanOrEqualTo(10000).WithMessage("Pay rate cannot exceed 10,000.");
        });
    }
}
