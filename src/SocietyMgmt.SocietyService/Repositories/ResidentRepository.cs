using Microsoft.EntityFrameworkCore;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.SocietyService.Data;

namespace SocietyMgmt.SocietyService.Repositories;

/// <summary>
/// Repository interface for Resident entity.
/// </summary>
public interface IResidentRepository
{
    Task<Resident?> GetByIdAsync(Guid id);
    Task<Resident?> GetByIdWithDetailsAsync(Guid id);
    Task<Resident?> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Resident>> GetAllAsync();
    Task<IEnumerable<Resident>> GetBySocietyIdAsync(Guid societyId);
    Task<IEnumerable<Resident>> GetByUnitIdAsync(Guid unitId);
    Task<IEnumerable<Resident>> GetPendingApprovalsAsync(Guid societyId);
    Task<bool> ExistsByUserIdAsync(Guid userId);
    Task<Resident> AddAsync(Resident resident);
    void Update(Resident resident);
    void SoftDelete(Resident resident, Guid? deletedBy = null);
    Task<int> CountBySocietyAsync(Guid societyId);
    Task<int> CountPendingAsync(Guid societyId);
    IQueryable<Resident> Query();
}

/// <summary>
/// Resident repository implementation.
/// </summary>
public class ResidentRepository : Repository<Resident>, IResidentRepository
{
    public ResidentRepository(SocietyDbContext context) : base(context)
    {
    }

    public async Task<Resident?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _context.Residents
            .Include(r => r.Society)
            .Include(r => r.Unit)
                .ThenInclude(u => u.Building)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Resident?> GetByUserIdAsync(Guid userId)
    {
        return await _context.Residents
            .Include(r => r.Society)
            .Include(r => r.Unit)
                .ThenInclude(u => u.Building)
            .FirstOrDefaultAsync(r => r.UserId == userId);
    }

    public async Task<IEnumerable<Resident>> GetBySocietyIdAsync(Guid societyId)
    {
        return await _context.Residents
            .Include(r => r.Unit)
                .ThenInclude(u => u.Building)
            .Where(r => r.SocietyId == societyId)
            .OrderBy(r => r.Unit.Building.Name)
            .ThenBy(r => r.Unit.UnitNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<Resident>> GetByUnitIdAsync(Guid unitId)
    {
        return await _context.Residents
            .Include(r => r.Unit)
            .Where(r => r.UnitId == unitId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Resident>> GetPendingApprovalsAsync(Guid societyId)
    {
        return await _context.Residents
            .Include(r => r.Unit)
                .ThenInclude(u => u.Building)
            .Where(r => r.SocietyId == societyId && r.Status == ResidentStatus.Pending)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> ExistsByUserIdAsync(Guid userId)
    {
        return await _context.Residents.AnyAsync(r => r.UserId == userId);
    }

    public async Task<int> CountBySocietyAsync(Guid societyId)
    {
        return await _context.Residents
            .CountAsync(r => r.SocietyId == societyId && r.IsActive);
    }

    public async Task<int> CountPendingAsync(Guid societyId)
    {
        return await _context.Residents
            .CountAsync(r => r.SocietyId == societyId && r.Status == ResidentStatus.Pending);
    }
}
