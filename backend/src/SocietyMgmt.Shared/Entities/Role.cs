using System.ComponentModel.DataAnnotations;

namespace SocietyMgmt.Shared.Entities;

/// <summary>
/// Role entity for authorization management.
/// Defines roles like Admin, Resident, Guard, etc.
/// </summary>
public class Role : BaseEntity
{
    /// <summary>
    /// Role name (e.g., Admin, Resident)
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Role description
    /// </summary>
    [MaxLength(255)]
    public string? Description { get; set; }

    /// <summary>
    /// Normalized role name for comparison
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string NormalizedName { get; set; } = string.Empty;

    // Navigation Properties

    /// <summary>
    /// Users assigned to this role
    /// </summary>
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

/// <summary>
/// Static class containing predefined role names
/// </summary>
public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Resident = "Resident";
    public const string Guard = "Guard";
    public const string SuperAdmin = "SuperAdmin";
}
