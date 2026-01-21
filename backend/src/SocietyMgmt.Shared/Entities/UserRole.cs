using System.ComponentModel.DataAnnotations;

namespace SocietyMgmt.Shared.Entities;

/// <summary>
/// Junction table for User-Role many-to-many relationship.
/// Allows a user to have multiple roles.
/// </summary>
public class UserRole
{
    /// <summary>
    /// User ID
    /// </summary>
    [Required]
    public Guid UserId { get; set; }

    /// <summary>
    /// Role ID
    /// </summary>
    [Required]
    public Guid RoleId { get; set; }

    /// <summary>
    /// When this role was assigned
    /// </summary>
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Who assigned this role
    /// </summary>
    public Guid? AssignedBy { get; set; }

    // Navigation Properties

    /// <summary>
    /// User entity
    /// </summary>
    public virtual User User { get; set; } = null!;

    /// <summary>
    /// Role entity
    /// </summary>
    public virtual Role Role { get; set; } = null!;
}
