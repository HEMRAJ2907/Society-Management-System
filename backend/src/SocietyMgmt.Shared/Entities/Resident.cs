using System.ComponentModel.DataAnnotations;

namespace SocietyMgmt.Shared.Entities;

/// <summary>
/// Resident entity extending User with resident-specific details.
/// Links users to their units and societies.
/// </summary>
public class Resident : BaseEntity
{
    /// <summary>
    /// User ID (links to User entity)
    /// </summary>
    [Required]
    public Guid UserId { get; set; }

    /// <summary>
    /// Society ID this resident belongs to
    /// </summary>
    [Required]
    public Guid SocietyId { get; set; }

    /// <summary>
    /// Unit ID this resident lives in
    /// </summary>
    [Required]
    public Guid UnitId { get; set; }

    /// <summary>
    /// Resident type (Owner/Tenant)
    /// </summary>
    [Required]
    public ResidentType ResidentType { get; set; } = ResidentType.Owner;

    /// <summary>
    /// Move-in date
    /// </summary>
    public DateTime? MoveInDate { get; set; }

    /// <summary>
    /// Move-out date (if applicable)
    /// </summary>
    public DateTime? MoveOutDate { get; set; }

    /// <summary>
    /// Emergency contact name
    /// </summary>
    [MaxLength(100)]
    public string? EmergencyContactName { get; set; }

    /// <summary>
    /// Emergency contact phone
    /// </summary>
    [MaxLength(20)]
    public string? EmergencyContactPhone { get; set; }

    /// <summary>
    /// Vehicle count
    /// </summary>
    public int VehicleCount { get; set; } = 0;

    /// <summary>
    /// Number of family members
    /// </summary>
    public int FamilyMemberCount { get; set; } = 1;

    /// <summary>
    /// Is primary resident of the unit
    /// </summary>
    public bool IsPrimaryResident { get; set; } = false;

    /// <summary>
    /// Resident approval status
    /// </summary>
    public ResidentStatus Status { get; set; } = ResidentStatus.Pending;

    /// <summary>
    /// Approval date
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// Who approved this resident
    /// </summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>
    /// Notes/Comments
    /// </summary>
    [MaxLength(1000)]
    public string? Notes { get; set; }

    // Navigation Properties

    /// <summary>
    /// User entity
    /// </summary>
    public virtual User User { get; set; } = null!;

    /// <summary>
    /// Society entity
    /// </summary>
    public virtual Society Society { get; set; } = null!;

    /// <summary>
    /// Unit entity
    /// </summary>
    public virtual Unit Unit { get; set; } = null!;

    /// <summary>
    /// Entry/Exit logs for this resident
    /// </summary>
    public virtual ICollection<EntryExitLog> EntryExitLogs { get; set; } = new List<EntryExitLog>();
}

/// <summary>
/// Enum for resident type
/// </summary>
public enum ResidentType
{
    Owner = 1,
    Tenant = 2,
    FamilyMember = 3
}

/// <summary>
/// Enum for resident status
/// </summary>
public enum ResidentStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Deactivated = 4
}
