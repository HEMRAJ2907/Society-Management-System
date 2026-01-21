using FluentValidation;
using SocietyMgmt.Shared.DTOs.Society;

namespace SocietyMgmt.Shared.Validators;

/// <summary>
/// Validator for create society request
/// </summary>
public class CreateSocietyValidator : AbstractValidator<CreateSocietyDto>
{
    public CreateSocietyValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Society name is required")
            .MaximumLength(200).WithMessage("Society name cannot exceed 200 characters");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Society code is required")
            .MaximumLength(50).WithMessage("Society code cannot exceed 50 characters")
            .Matches("^[A-Z0-9-]+$").WithMessage("Society code must contain only uppercase letters, numbers, and hyphens");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required")
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required")
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters");

        RuleFor(x => x.State)
            .NotEmpty().WithMessage("State is required")
            .MaximumLength(100).WithMessage("State cannot exceed 100 characters");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required")
            .MaximumLength(100).WithMessage("Country cannot exceed 100 characters");

        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email format");

        RuleFor(x => x.TotalUnits)
            .GreaterThan(0).WithMessage("Total units must be greater than 0");

        RuleFor(x => x.NumberOfBuildings)
            .GreaterThanOrEqualTo(0).WithMessage("Number of buildings cannot be negative");
    }
}

/// <summary>
/// Validator for create resident request
/// </summary>
public class CreateResidentValidator : AbstractValidator<CreateResidentDto>
{
    public CreateResidentValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters");

        RuleFor(x => x.SocietyId)
            .NotEmpty().WithMessage("Society is required");

        RuleFor(x => x.UnitId)
            .NotEmpty().WithMessage("Unit is required");

        RuleFor(x => x.ResidentType)
            .IsInEnum().WithMessage("Invalid resident type");

        RuleFor(x => x.VehicleCount)
            .GreaterThanOrEqualTo(0).WithMessage("Vehicle count cannot be negative");

        RuleFor(x => x.FamilyMemberCount)
            .GreaterThan(0).WithMessage("Family member count must be at least 1");
    }
}

/// <summary>
/// Validator for create building request
/// </summary>
public class CreateBuildingValidator : AbstractValidator<CreateBuildingDto>
{
    public CreateBuildingValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Building name is required")
            .MaximumLength(100).WithMessage("Building name cannot exceed 100 characters");

        RuleFor(x => x.SocietyId)
            .NotEmpty().WithMessage("Society is required");

        RuleFor(x => x.NumberOfFloors)
            .GreaterThan(0).WithMessage("Number of floors must be greater than 0");

        RuleFor(x => x.UnitsPerFloor)
            .GreaterThan(0).WithMessage("Units per floor must be greater than 0");
    }
}

/// <summary>
/// Validator for create unit request
/// </summary>
public class CreateUnitValidator : AbstractValidator<CreateUnitDto>
{
    public CreateUnitValidator()
    {
        RuleFor(x => x.UnitNumber)
            .NotEmpty().WithMessage("Unit number is required")
            .MaximumLength(20).WithMessage("Unit number cannot exceed 20 characters");

        RuleFor(x => x.BuildingId)
            .NotEmpty().WithMessage("Building is required");

        RuleFor(x => x.FloorNumber)
            .GreaterThanOrEqualTo(0).WithMessage("Floor number cannot be negative");

        RuleFor(x => x.AreaInSqFt)
            .GreaterThan(0).When(x => x.AreaInSqFt.HasValue)
            .WithMessage("Area must be greater than 0");
    }
}
