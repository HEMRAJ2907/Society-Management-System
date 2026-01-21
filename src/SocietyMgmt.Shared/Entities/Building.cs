using System.ComponentModel.DataAnnotations;

namespace SocietyMgmt.Shared.Entities;

/// <summary>
/// Building/Tower entity within a society.
/// Represents individual buildings or towers.
/// </summary>
public class Building : BaseEntity
{
    /// <summary>
    /// Building name (e.g., "Tower A", "Block 1")
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Building code
    /// </summary>
    [MaxLength(20)]
    public string? Code { get; set; }

    /// <summary>
    /// Number of floors
    /// </summary>
    public int NumberOfFloors { get; set; }

    /// <summary>
    /// Units per floor
    /// </summary>
    public int UnitsPerFloor { get; set; }

    /// <summary>
    /// Total units in this building
    /// </summary>
    public int TotalUnits { get; set; }

    /// <summary>
    /// Building description
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Society ID this building belongs to
    /// </summary>
    [Required]
    public Guid SocietyId { get; set; }

    // Navigation Properties

    /// <summary>
    /// Society this building belongs to
    /// </summary>
    public virtual Society Society { get; set; } = null!;

    /// <summary>
    /// Units/Flats in this building
    /// </summary>
    public virtual ICollection<Unit> Units { get; set; } = new List<Unit>();
}
