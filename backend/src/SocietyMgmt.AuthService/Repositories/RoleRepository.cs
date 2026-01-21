using Microsoft.EntityFrameworkCore;
using SocietyMgmt.AuthService.Data;
using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.AuthService.Repositories;

/// <summary>
/// Repository interface for Role entity operations.
/// </summary>
public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(Guid id);
    Task<Role?> GetByNameAsync(string name);
    Task<IEnumerable<Role>> GetAllAsync();
    Task<IEnumerable<Role>> GetByIdsAsync(IEnumerable<Guid> ids);
    Task<bool> ExistsByNameAsync(string name);
    Task<Role> AddAsync(Role role);
    void Update(Role role);
}

/// <summary>
/// Role repository implementation.
/// </summary>
public class RoleRepository : Repository<Role>, IRoleRepository
{
    public RoleRepository(AuthDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Get role by name
    /// </summary>
    public async Task<Role?> GetByNameAsync(string name)
    {
        return await _context.Roles
            .FirstOrDefaultAsync(r => r.NormalizedName == name.ToUpper());
    }

    /// <summary>
    /// Get roles by IDs
    /// </summary>
    public async Task<IEnumerable<Role>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        return await _context.Roles
            .Where(r => ids.Contains(r.Id))
            .ToListAsync();
    }

    /// <summary>
    /// Check if role exists by name
    /// </summary>
    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _context.Roles
            .AnyAsync(r => r.NormalizedName == name.ToUpper());
    }
}
