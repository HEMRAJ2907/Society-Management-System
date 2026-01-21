using Microsoft.EntityFrameworkCore;
using SocietyMgmt.AuthService.Data;
using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.AuthService.Repositories;

/// <summary>
/// Repository interface for RefreshToken entity operations.
/// </summary>
public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<IEnumerable<RefreshToken>> GetActiveTokensByUserIdAsync(Guid userId);
    Task<RefreshToken> AddAsync(RefreshToken token);
    void Update(RefreshToken token);
    Task RevokeAllByUserIdAsync(Guid userId, string? reason = null);
    Task CleanupExpiredTokensAsync();
}

/// <summary>
/// RefreshToken repository implementation.
/// </summary>
public class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(AuthDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Get refresh token by token string
    /// </summary>
    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token);
    }

    /// <summary>
    /// Get active (non-revoked, non-expired) tokens for a user
    /// </summary>
    public async Task<IEnumerable<RefreshToken>> GetActiveTokensByUserIdAsync(Guid userId)
    {
        return await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked && rt.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();
    }

    /// <summary>
    /// Revoke all tokens for a user
    /// </summary>
    public async Task RevokeAllByUserIdAsync(Guid userId, string? reason = null)
    {
        var tokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
            token.RevokedReason = reason ?? "User logged out";
        }

        _context.RefreshTokens.UpdateRange(tokens);
    }

    /// <summary>
    /// Cleanup expired tokens (for maintenance)
    /// </summary>
    public async Task CleanupExpiredTokensAsync()
    {
        var expiredTokens = await _context.RefreshTokens
            .Where(rt => rt.ExpiresAt < DateTime.UtcNow.AddDays(-30)) // Keep 30 days for audit
            .ToListAsync();

        _context.RefreshTokens.RemoveRange(expiredTokens);
    }
}
