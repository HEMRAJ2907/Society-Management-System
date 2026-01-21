using FluentValidation;
using SocietyMgmt.Shared.DTOs.EntryExit;

namespace SocietyMgmt.Shared.Validators;

/// <summary>
/// Validator for check-in request
/// </summary>
public class CheckInValidator : AbstractValidator<CheckInDto>
{
    public CheckInValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage("Resident ID is required");

        RuleFor(x => x.SocietyId)
            .NotEmpty().WithMessage("Society ID is required");

        RuleFor(x => x.VerificationMethod)
            .IsInEnum().WithMessage("Invalid verification method");

        RuleFor(x => x.GateName)
            .MaximumLength(100).WithMessage("Gate name cannot exceed 100 characters");

        RuleFor(x => x.Purpose)
            .MaximumLength(255).WithMessage("Purpose cannot exceed 255 characters");

        RuleFor(x => x.VehicleNumber)
            .MaximumLength(20).WithMessage("Vehicle number cannot exceed 20 characters");

        RuleFor(x => x.AccompanyingPersons)
            .GreaterThanOrEqualTo(0).WithMessage("Accompanying persons cannot be negative");

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters");
    }
}

/// <summary>
/// Validator for check-out request
/// </summary>
public class CheckOutValidator : AbstractValidator<CheckOutDto>
{
    public CheckOutValidator()
    {
        RuleFor(x => x.ResidentId)
            .NotEmpty().WithMessage("Resident ID is required");

        RuleFor(x => x.SocietyId)
            .NotEmpty().WithMessage("Society ID is required");

        RuleFor(x => x.VerificationMethod)
            .IsInEnum().WithMessage("Invalid verification method");

        RuleFor(x => x.GateName)
            .MaximumLength(100).WithMessage("Gate name cannot exceed 100 characters");

        RuleFor(x => x.AccompanyingPersons)
            .GreaterThanOrEqualTo(0).WithMessage("Accompanying persons cannot be negative");

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters");
    }
}

/// <summary>
/// Validator for entry/exit filter request
/// </summary>
public class EntryExitFilterValidator : AbstractValidator<EntryExitFilterDto>
{
    public EntryExitFilterValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0).WithMessage("Page number must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("Page size must be greater than 0")
            .LessThanOrEqualTo(100).WithMessage("Page size cannot exceed 100");

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
            .WithMessage("To date must be greater than or equal to from date");
    }
}
