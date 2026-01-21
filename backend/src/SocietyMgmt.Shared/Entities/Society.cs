using System.ComponentModel.DataAnnotations;

namespace SocietyMgmt.Shared.Entities;

/// <summary>
/// Society entity representing a residential society/apartment complex.
/// Contains society details and configuration.
/// </summary>
public class Society : BaseEntity
{
    /// <summary>
    /// Society name
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Society code (unique identifier)
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Full address of the society
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// City
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// State/Province
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string State { get; set; } = string.Empty;

    /// <summary>
    /// Country
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// Postal/Zip code
    /// </summary>
    [MaxLength(20)]
    public string? PostalCode { get; set; }

    /// <summary>
    /// Contact phone number
    /// </summary>
    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Contact email
    /// </summary>
    [MaxLength(255)]
    [EmailAddress]
    public string? Email { get; set; }

    /// <summary>
    /// Society website
    /// </summary>
    [MaxLength(255)]
    public string? Website { get; set; }

    /// <summary>
    /// Society logo URL
    /// </summary>
    [MaxLength(500)]
    public string? LogoUrl { get; set; }

    /// <summary>
    /// Total number of units/flats
    /// </summary>
    public int TotalUnits { get; set; }

    /// <summary>
    /// Number of buildings/towers
    /// </summary>
    public int NumberOfBuildings { get; set; }

    /// <summary>
    /// Society registration number
    /// </summary>
    [MaxLength(100)]
    public string? RegistrationNumber { get; set; }

    /// <summary>
    /// Date when society was established
    /// </summary>
    public DateTime? EstablishedDate { get; set; }

    /// <summary>
    /// Description/About the society
    /// </summary>
    [MaxLength(2000)]
    public string? Description { get; set; }

    // Navigation Properties

    /// <summary>
    /// Buildings in this society
    /// </summary>
    public virtual ICollection<Building> Buildings { get; set; } = new List<Building>();

    /// <summary>
    /// Residents in this society
    /// </summary>
    public virtual ICollection<Resident> Residents { get; set; } = new List<Resident>();
}
