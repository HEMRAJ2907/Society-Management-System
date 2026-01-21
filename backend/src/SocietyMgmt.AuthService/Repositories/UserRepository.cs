using Microsoft.EntityFrameworkCore;
using SocietyMgmt.AuthService.Data;
using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.AuthService.Repositories;

/// <summary>
/// Repository interface for User entity operations.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByIdWithRolesAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByEmailWithRolesAsync(string email);
    Task<IEnumerable<User>> GetAllAsync();
    Task<IEnumerable<User>> GetAllWithRolesAsync();
    Task<bool> ExistsByEmailAsync(string email);
    Task<User> AddAsync(User user);
    void Update(User user);
    void SoftDelete(User user, Guid? deletedBy = null);
    Task<int> CountAsync();
    IQueryable<User> Query();
}

/// <summary>
/// User repository implementation with specialized queries.
/// </summary>
public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AuthDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Get user by ID with roles loaded
    /// </summary>
    public async Task<User?> GetByIdWithRolesAsync(Guid id)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    /// <summary>
    /// Get user by email
    /// </summary>
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }

    /// <summary>
    /// Get user by email with roles loaded
    /// </summary>
    public async Task<User?> GetByEmailWithRolesAsync(string email)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }

    /// <summary>
    /// Get all users with roles
    /// </summary>
    public async Task<IEnumerable<User>> GetAllWithRolesAsync()
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Where(u => !u.IsDeleted)
            .OrderBy(u => u.FirstName)
            .ThenBy(u => u.LastName)
            .ToListAsync();
    }

    /// <summary>
    /// Check if user exists by email
    /// </summary>
    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email.ToLower() == email.ToLower());
    }

    /// <summary>
    /// Get user count
    /// </summary>
    public new async Task<int> CountAsync()
    {
        return await _context.Users.CountAsync();
    }
}
