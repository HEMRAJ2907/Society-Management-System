using System.ComponentModel.DataAnnotations;

namespace SocietyMgmt.Shared.Entities;

/// <summary>
/// Unit/Flat entity representing individual residential units.
/// </summary>
public class Unit : BaseEntity
{
    /// <summary>
    /// Unit number (e.g., "101", "A-501")
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string UnitNumber { get; set; } = string.Empty;

    /// <summary>
    /// Floor number
    /// </summary>
    public int FloorNumber { get; set; }

    /// <summary>
    /// Unit type (e.g., "1BHK", "2BHK", "3BHK")
    /// </summary>
    [MaxLength(50)]
    public string? UnitType { get; set; }

    /// <summary>
    /// Area in square feet
    /// </summary>
    public decimal? AreaInSqFt { get; set; }

    /// <summary>
    /// Is the unit occupied
    /// </summary>
    public bool IsOccupied { get; set; } = false;

    /// <summary>
    /// Building ID this unit belongs to
    /// </summary>
    [Required]
    public Guid BuildingId { get; set; }

    // Navigation Properties

    /// <summary>
    /// Building this unit belongs to
    /// </summary>
    public virtual Building Building { get; set; } = null!;

    /// <summary>
    /// Residents in this unit
    /// </summary>
    public virtual ICollection<Resident> Residents { get; set; } = new List<Resident>();
}
