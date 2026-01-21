using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.Shared.DTOs.Society;

/// <summary>
/// DTO for resident information
/// </summary>
public class ResidentDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? PhoneNumber { get; set; }
    public string? ProfilePictureUrl { get; set; }
    
    public Guid SocietyId { get; set; }
    public string? SocietyName { get; set; }
    
    public Guid UnitId { get; set; }
    public string? UnitNumber { get; set; }
    public string? BuildingName { get; set; }
    
    public ResidentType ResidentType { get; set; }
    public string ResidentTypeDisplay => ResidentType.ToString();
    
    public DateTime? MoveInDate { get; set; }
    public DateTime? MoveOutDate { get; set; }
    
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    
    public int VehicleCount { get; set; }
    public int FamilyMemberCount { get; set; }
    
    public bool IsPrimaryResident { get; set; }
    public ResidentStatus Status { get; set; }
    public string StatusDisplay => Status.ToString();
    
    public DateTime? ApprovedAt { get; set; }
    public string? Notes { get; set; }
    
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for creating a resident
/// </summary>
public class CreateResidentDto
{
    // User details (creates a new user)
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    
    // Resident details
    public Guid SocietyId { get; set; }
    public Guid UnitId { get; set; }
    public ResidentType ResidentType { get; set; } = ResidentType.Owner;
    public DateTime? MoveInDate { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public int VehicleCount { get; set; } = 0;
    public int FamilyMemberCount { get; set; } = 1;
    public bool IsPrimaryResident { get; set; } = false;
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for updating a resident
/// </summary>
public class UpdateResidentDto
{
    public Guid? UnitId { get; set; }
    public ResidentType? ResidentType { get; set; }
    public DateTime? MoveInDate { get; set; }
    public DateTime? MoveOutDate { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public int? VehicleCount { get; set; }
    public int? FamilyMemberCount { get; set; }
    public bool? IsPrimaryResident { get; set; }
    public ResidentStatus? Status { get; set; }
    public string? Notes { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for approving/rejecting a resident
/// </summary>
public class ApproveResidentDto
{
    public Guid ResidentId { get; set; }
    public bool Approve { get; set; }
    public string? Notes { get; set; }
}
