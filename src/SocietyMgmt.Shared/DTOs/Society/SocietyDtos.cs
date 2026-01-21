namespace SocietyMgmt.Shared.DTOs.Society;

/// <summary>
/// DTO for society information
/// </summary>
public class SocietyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? LogoUrl { get; set; }
    public int TotalUnits { get; set; }
    public int NumberOfBuildings { get; set; }
    public string? RegistrationNumber { get; set; }
    public DateTime? EstablishedDate { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for creating a new society
/// </summary>
public class CreateSocietyDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public int TotalUnits { get; set; }
    public int NumberOfBuildings { get; set; }
    public string? RegistrationNumber { get; set; }
    public DateTime? EstablishedDate { get; set; }
    public string? Description { get; set; }
}

/// <summary>
/// DTO for updating a society
/// </summary>
public class UpdateSocietyDto
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? LogoUrl { get; set; }
    public int? TotalUnits { get; set; }
    public int? NumberOfBuildings { get; set; }
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}
