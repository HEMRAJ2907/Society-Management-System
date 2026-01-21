using System.ComponentModel.DataAnnotations;

namespace SocietyMgmt.Shared.Entities;

/// <summary>
/// Refresh token entity for JWT token renewal.
/// Stores refresh tokens with expiration for security.
/// </summary>
public class RefreshToken : BaseEntity
{
    /// <summary>
    /// The refresh token string
    /// </summary>
    [Required]
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// User ID this token belongs to
    /// </summary>
    [Required]
    public Guid UserId { get; set; }

    /// <summary>
    /// Token expiration date
    /// </summary>
    [Required]
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Whether the token has been revoked
    /// </summary>
    public bool IsRevoked { get; set; } = false;

    /// <summary>
    /// When the token was revoked
    /// </summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>
    /// IP address from which this token was created
    /// </summary>
    [MaxLength(50)]
    public string? CreatedByIp { get; set; }

    /// <summary>
    /// IP address from which this token was revoked
    /// </summary>
    [MaxLength(50)]
    public string? RevokedByIp { get; set; }

    /// <summary>
    /// Token that replaced this one (if revoked due to rotation)
    /// </summary>
    [MaxLength(500)]
    public string? ReplacedByToken { get; set; }

    /// <summary>
    /// Reason for revocation
    /// </summary>
    [MaxLength(255)]
    public string? RevokedReason { get; set; }

    /// <summary>
    /// Device/User Agent information
    /// </summary>
    [MaxLength(500)]
    public string? DeviceInfo { get; set; }

    // Navigation Properties

    /// <summary>
    /// User this token belongs to
    /// </summary>
    public virtual User User { get; set; } = null!;

    /// <summary>
    /// Check if the token is expired
    /// </summary>
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    /// <summary>
    /// Check if the token is active (not expired and not revoked)
    /// </summary>
    public bool IsTokenActive => !IsRevoked && !IsExpired;
}
