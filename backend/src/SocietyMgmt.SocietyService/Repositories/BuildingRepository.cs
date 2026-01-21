using Microsoft.EntityFrameworkCore;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.SocietyService.Data;

namespace SocietyMgmt.SocietyService.Repositories;

/// <summary>
/// Repository interface for Building entity.
/// </summary>
public interface IBuildingRepository
{
    Task<Building?> GetByIdAsync(Guid id);
    Task<Building?> GetByIdWithUnitsAsync(Guid id);
    Task<IEnumerable<Building>> GetBySocietyIdAsync(Guid societyId);
    Task<Building> AddAsync(Building building);
    void Update(Building building);
    void SoftDelete(Building building, Guid? deletedBy = null);
}

/// <summary>
/// Building repository implementation.
/// </summary>
public class BuildingRepository : Repository<Building>, IBuildingRepository
{
    public BuildingRepository(SocietyDbContext context) : base(context)
    {
    }

    public async Task<Building?> GetByIdWithUnitsAsync(Guid id)
    {
        return await _context.Buildings
            .Include(b => b.Units)
            .Include(b => b.Society)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<Building>> GetBySocietyIdAsync(Guid societyId)
    {
        return await _context.Buildings
            .Include(b => b.Units)
            .Where(b => b.SocietyId == societyId)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }
}

/// <summary>
/// Repository interface for Unit entity.
/// </summary>
public interface IUnitRepository
{
    Task<Unit?> GetByIdAsync(Guid id);
    Task<Unit?> GetByIdWithResidentsAsync(Guid id);
    Task<IEnumerable<Unit>> GetByBuildingIdAsync(Guid buildingId);
    Task<IEnumerable<Unit>> GetBySocietyIdAsync(Guid societyId);
    Task<IEnumerable<Unit>> GetAvailableUnitsAsync(Guid societyId);
    Task<bool> ExistsInBuildingAsync(Guid buildingId, string unitNumber);
    Task<Unit> AddAsync(Unit unit);
    void Update(Unit unit);
    void SoftDelete(Unit unit, Guid? deletedBy = null);
}

/// <summary>
/// Unit repository implementation.
/// </summary>
public class UnitRepository : Repository<Unit>, IUnitRepository
{
    public UnitRepository(SocietyDbContext context) : base(context)
    {
    }

    public async Task<Unit?> GetByIdWithResidentsAsync(Guid id)
    {
        return await _context.Units
            .Include(u => u.Building)
            .Include(u => u.Residents)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<Unit>> GetByBuildingIdAsync(Guid buildingId)
    {
        return await _context.Units
            .Include(u => u.Building)
            .Where(u => u.BuildingId == buildingId)
            .OrderBy(u => u.FloorNumber)
            .ThenBy(u => u.UnitNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<Unit>> GetBySocietyIdAsync(Guid societyId)
    {
        return await _context.Units
            .Include(u => u.Building)
            .Where(u => u.Building.SocietyId == societyId)
            .OrderBy(u => u.Building.Name)
            .ThenBy(u => u.FloorNumber)
            .ThenBy(u => u.UnitNumber)
            .ToListAsync();
    }

    public async Task<IEnumerable<Unit>> GetAvailableUnitsAsync(Guid societyId)
    {
        return await _context.Units
            .Include(u => u.Building)
            .Where(u => u.Building.SocietyId == societyId && !u.IsOccupied)
            .OrderBy(u => u.Building.Name)
            .ThenBy(u => u.UnitNumber)
            .ToListAsync();
    }

    public async Task<bool> ExistsInBuildingAsync(Guid buildingId, string unitNumber)
    {
        return await _context.Units
            .AnyAsync(u => u.BuildingId == buildingId && u.UnitNumber.ToUpper() == unitNumber.ToUpper());
    }
}
