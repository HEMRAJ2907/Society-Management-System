using SocietyMgmt.Shared.DTOs.Auth;

namespace SocietyMgmt.AuthService.Services;

/// <summary>
/// Interface for authentication service operations.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Authenticate user with email and password
    /// </summary>
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, string? ipAddress = null);

    /// <summary>
    /// Register a new user
    /// </summary>
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);

    /// <summary>
    /// Refresh access token using refresh token
    /// </summary>
    Task<AuthResponseDto> RefreshTokenAsync(string refreshToken, string? ipAddress = null);

    /// <summary>
    /// Revoke refresh token (logout)
    /// </summary>
    Task<bool> LogoutAsync(string refreshToken, string? ipAddress = null);

    /// <summary>
    /// Revoke all refresh tokens for a user
    /// </summary>
    Task<bool> LogoutAllDevicesAsync(Guid userId);

    /// <summary>
    /// Change user password
    /// </summary>
    Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordDto request);

    /// <summary>
    /// Initiate password reset
    /// </summary>
    Task<bool> ForgotPasswordAsync(string email);

    /// <summary>
    /// Reset password with token
    /// </summary>
    Task<bool> ResetPasswordAsync(ResetPasswordDto request);

    /// <summary>
    /// Verify email address
    /// </summary>
    Task<bool> VerifyEmailAsync(string token);
}
