using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SocietyMgmt.AuthService.Repositories;
using SocietyMgmt.Shared.Configuration;
using SocietyMgmt.Shared.DTOs.Auth;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.Shared.Exceptions;
using SocietyMgmt.Shared.Interfaces;
using SocietyMgmt.Shared.Mappings;

namespace SocietyMgmt.AuthService.Services;

/// <summary>
/// Authentication service implementation.
/// Handles login, registration, token management, and password operations.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork,
        IOptions<JwtSettings> jwtSettings,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, string? ipAddress = null)
    {
        try
        {
            // Find user by email
            var user = await _userRepository.GetByEmailWithRolesAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("Login attempt with invalid email: {Email}", request.Email);
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password"
                };
            }

            // Check if account is locked
            if (user.LockoutEndAt.HasValue && user.LockoutEndAt > DateTime.UtcNow)
            {
                _logger.LogWarning("Login attempt on locked account: {Email}", request.Email);
                return new AuthResponseDto
                {
                    Success = false,
                    Message = $"Account is locked. Please try again after {user.LockoutEndAt.Value:HH:mm} UTC"
                };
            }

            // Check if account is active
            if (!user.IsActive)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Account is deactivated. Please contact administrator."
                };
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                // Increment failed login attempts
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= 5)
                {
                    user.LockoutEndAt = DateTime.UtcNow.AddMinutes(30);
                    _logger.LogWarning("Account locked due to failed attempts: {Email}", request.Email);
                }
                _userRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password"
                };
            }

            // Reset failed login attempts on successful login
            user.FailedLoginAttempts = 0;
            user.LockoutEndAt = null;
            user.LastLoginAt = DateTime.UtcNow;
            _userRepository.Update(user);

            // Generate tokens
            var accessToken = GenerateAccessToken(user);
            var refreshToken = await GenerateRefreshTokenAsync(user.Id, ipAddress);

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User logged in successfully: {Email}", request.Email);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful",
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                RefreshTokenExpiry = refreshToken.ExpiresAt,
                User = user.ToDto()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for {Email}", request.Email);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        try
        {
            // Check if email already exists
            if (await _userRepository.ExistsByEmailAsync(request.Email))
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email is already registered"
                };
            }

            // Create new user
            var user = new User
            {
                Email = request.Email.ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                EmailVerificationToken = GenerateRandomToken()
            };

            await _userRepository.AddAsync(user);

            // Assign default Resident role
            var residentRole = await _roleRepository.GetByNameAsync(RoleNames.Resident);
            if (residentRole != null)
            {
                user.UserRoles.Add(new UserRole
                {
                    UserId = user.Id,
                    RoleId = residentRole.Id
                });
            }

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("New user registered: {Email}", request.Email);

            // TODO: Send verification email

            return new AuthResponseDto
            {
                Success = true,
                Message = "Registration successful. Please verify your email.",
                User = user.ToDto()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for {Email}", request.Email);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken, string? ipAddress = null)
    {
        try
        {
            var token = await _refreshTokenRepository.GetByTokenAsync(refreshToken);
            if (token == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid refresh token"
                };
            }

            if (!token.IsTokenActive)
            {
                // Token is revoked or expired - revoke all descendant tokens
                await _refreshTokenRepository.RevokeAllByUserIdAsync(token.UserId, "Attempted reuse of revoked token");
                await _unitOfWork.SaveChangesAsync();

                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Refresh token is expired or revoked"
                };
            }

            // Get user with roles
            var user = await _userRepository.GetByIdWithRolesAsync(token.UserId);
            if (user == null || !user.IsActive)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "User not found or inactive"
                };
            }

            // Rotate refresh token
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
            token.RevokedByIp = ipAddress;
            token.RevokedReason = "Replaced by new token";

            var newRefreshToken = await GenerateRefreshTokenAsync(user.Id, ipAddress);
            token.ReplacedByToken = newRefreshToken.Token;

            _refreshTokenRepository.Update(token);

            // Generate new access token
            var accessToken = GenerateAccessToken(user);

            await _unitOfWork.SaveChangesAsync();

            return new AuthResponseDto
            {
                Success = true,
                Message = "Token refreshed successfully",
                AccessToken = accessToken,
                RefreshToken = newRefreshToken.Token,
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                RefreshTokenExpiry = newRefreshToken.ExpiresAt,
                User = user.ToDto()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> LogoutAsync(string refreshToken, string? ipAddress = null)
    {
        var token = await _refreshTokenRepository.GetByTokenAsync(refreshToken);
        if (token == null)
            return false;

        token.IsRevoked = true;
        token.RevokedAt = DateTime.UtcNow;
        token.RevokedByIp = ipAddress;
        token.RevokedReason = "User logged out";

        _refreshTokenRepository.Update(token);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    /// <inheritdoc />
    public async Task<bool> LogoutAllDevicesAsync(Guid userId)
    {
        await _refreshTokenRepository.RevokeAllByUserIdAsync(userId, "Logged out from all devices");
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordDto request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new ValidationException("Current password is incorrect");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        _userRepository.Update(user);

        // Revoke all refresh tokens
        await _refreshTokenRepository.RevokeAllByUserIdAsync(userId, "Password changed");

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> ForgotPasswordAsync(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
        {
            // Don't reveal if email exists
            return true;
        }

        user.PasswordResetToken = GenerateRandomToken();
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync();

        // TODO: Send password reset email

        return true;
    }

    /// <inheritdoc />
    public async Task<bool> ResetPasswordAsync(ResetPasswordDto request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null ||
            user.PasswordResetToken != request.Token ||
            user.PasswordResetTokenExpiry < DateTime.UtcNow)
        {
            throw new ValidationException("Invalid or expired reset token");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        _userRepository.Update(user);

        // Revoke all refresh tokens
        await _refreshTokenRepository.RevokeAllByUserIdAsync(user.Id, "Password reset");

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> VerifyEmailAsync(string token)
    {
        // Use Query method from repository to find by token
        var user = _userRepository.Query()
            .FirstOrDefault(u => u.EmailVerificationToken == token);
        if (user == null)
        {
            throw new ValidationException("Invalid verification token");
        }

        user.IsEmailVerified = true;
        user.EmailVerificationToken = null;
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    #region Private Methods

    /// <summary>
    /// Generate JWT access token
    /// </summary>
    private string GenerateAccessToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new("firstName", user.FirstName),
            new("lastName", user.LastName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Add role claims
        foreach (var userRole in user.UserRoles)
        {
            if (userRole.Role != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
            }
        }

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Generate refresh token
    /// </summary>
    private async Task<RefreshToken> GenerateRefreshTokenAsync(Guid userId, string? ipAddress = null)
    {
        var refreshToken = new RefreshToken
        {
            Token = GenerateRandomToken(),
            UserId = userId,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            CreatedByIp = ipAddress
        };

        await _refreshTokenRepository.AddAsync(refreshToken);
        return refreshToken;
    }

    /// <summary>
    /// Generate random token for verification/reset
    /// </summary>
    private static string GenerateRandomToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    #endregion
}
