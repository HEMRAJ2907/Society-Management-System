using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.SocietyService.Data;

namespace SocietyMgmt.SocietyService.Repositories;

/// <summary>
/// Repository interface for Society entity.
/// </summary>
public interface ISocietyRepository
{
    Task<Society?> GetByIdAsync(Guid id);
    Task<Society?> GetByIdWithBuildingsAsync(Guid id);
    Task<Society?> GetByCodeAsync(string code);
    Task<IEnumerable<Society>> GetAllAsync();
    Task<IEnumerable<Society>> GetAllWithBuildingsAsync();
    Task<bool> ExistsByCodeAsync(string code);
    Task<Society> AddAsync(Society society);
    void Update(Society society);
    void SoftDelete(Society society, Guid? deletedBy = null);
    Task<int> CountAsync();
    IQueryable<Society> Query();
}

/// <summary>
/// Society repository implementation.
/// </summary>
public class SocietyRepository : Repository<Society>, ISocietyRepository
{
    public SocietyRepository(SocietyDbContext context) : base(context)
    {
    }

    public async Task<Society?> GetByIdWithBuildingsAsync(Guid id)
    {
        return await _context.Societies
            .Include(s => s.Buildings)
                .ThenInclude(b => b.Units)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Society?> GetByCodeAsync(string code)
    {
        return await _context.Societies
            .FirstOrDefaultAsync(s => s.Code.ToUpper() == code.ToUpper());
    }

    public async Task<IEnumerable<Society>> GetAllWithBuildingsAsync()
    {
        return await _context.Societies
            .Include(s => s.Buildings)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<bool> ExistsByCodeAsync(string code)
    {
        return await _context.Societies
            .AnyAsync(s => s.Code.ToUpper() == code.ToUpper());
    }

    public async Task<int> CountAsync()
    {
        return await _context.Societies.CountAsync();
    }
}
