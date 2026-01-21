using System.ComponentModel.DataAnnotations;

namespace SocietyMgmt.Shared.Entities;

/// <summary>
/// Entry/Exit log entity for tracking resident movements.
/// Records check-in and check-out times with audit information.
/// </summary>
public class EntryExitLog : BaseEntity
{
    /// <summary>
    /// Resident ID
    /// </summary>
    [Required]
    public Guid ResidentId { get; set; }

    /// <summary>
    /// Society ID
    /// </summary>
    [Required]
    public Guid SocietyId { get; set; }

    /// <summary>
    /// Entry type (Entry or Exit)
    /// </summary>
    [Required]
    public EntryExitType LogType { get; set; }

    /// <summary>
    /// Timestamp of the entry/exit
    /// </summary>
    [Required]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gate/Entry point name
    /// </summary>
    [MaxLength(100)]
    public string? GateName { get; set; }

    /// <summary>
    /// Method of verification (Manual, QR Code, RFID, etc.)
    /// </summary>
    public VerificationMethod VerificationMethod { get; set; } = VerificationMethod.Manual;

    /// <summary>
    /// Purpose of entry/exit
    /// </summary>
    [MaxLength(255)]
    public string? Purpose { get; set; }

    /// <summary>
    /// Vehicle number (if applicable)
    /// </summary>
    [MaxLength(20)]
    public string? VehicleNumber { get; set; }

    /// <summary>
    /// Number of accompanying persons
    /// </summary>
    public int AccompanyingPersons { get; set; } = 0;

    /// <summary>
    /// Notes/Remarks
    /// </summary>
    [MaxLength(500)]
    public string? Notes { get; set; }

    /// <summary>
    /// Verified by (Guard/Admin ID)
    /// </summary>
    public Guid? VerifiedBy { get; set; }

    /// <summary>
    /// Photo evidence URL (if captured)
    /// </summary>
    [MaxLength(500)]
    public string? PhotoUrl { get; set; }

    // Navigation Properties

    /// <summary>
    /// Resident entity
    /// </summary>
    public virtual Resident Resident { get; set; } = null!;
}

/// <summary>
/// Enum for entry/exit type
/// </summary>
public enum EntryExitType
{
    Entry = 1,
    Exit = 2
}

/// <summary>
/// Enum for verification method
/// </summary>
public enum VerificationMethod
{
    Manual = 1,
    QRCode = 2,
    RFID = 3,
    Biometric = 4,
    FaceRecognition = 5
}
