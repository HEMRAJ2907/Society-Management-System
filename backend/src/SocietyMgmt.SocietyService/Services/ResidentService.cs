using SocietyMgmt.Shared.DTOs.Common;
using SocietyMgmt.Shared.DTOs.Society;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.Shared.Exceptions;
using SocietyMgmt.Shared.Interfaces;
using SocietyMgmt.Shared.Mappings;
using SocietyMgmt.SocietyService.Repositories;

namespace SocietyMgmt.SocietyService.Services;

/// <summary>
/// Interface for Resident service operations.
/// </summary>
public interface IResidentService
{
    Task<ResidentDto?> GetByIdAsync(Guid id);
    Task<ResidentDto?> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<ResidentDto>> GetBySocietyIdAsync(Guid societyId);
    Task<IEnumerable<ResidentDto>> GetByUnitIdAsync(Guid unitId);
    Task<PagedResult<ResidentDto>> GetPagedAsync(Guid? societyId, PaginationParams pagination);
    Task<IEnumerable<ResidentDto>> GetPendingApprovalsAsync(Guid societyId);
    Task<ResidentDto> CreateAsync(CreateResidentDto dto, Guid createdBy);
    Task<ResidentDto> UpdateAsync(Guid id, UpdateResidentDto dto, Guid updatedBy);
    Task<ResidentDto> ApproveAsync(Guid id, bool approve, Guid approvedBy, string? notes = null);
    Task<bool> DeleteAsync(Guid id, Guid deletedBy);
}

/// <summary>
/// Resident service implementation.
/// </summary>
public class ResidentService : IResidentService
{
    private readonly IResidentRepository _residentRepository;
    private readonly IUnitRepository _unitRepository;
    private readonly ISocietyRepository _societyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ResidentService> _logger;

    public ResidentService(
        IResidentRepository residentRepository,
        IUnitRepository unitRepository,
        ISocietyRepository societyRepository,
        IUnitOfWork unitOfWork,
        ILogger<ResidentService> logger)
    {
        _residentRepository = residentRepository;
        _unitRepository = unitRepository;
        _societyRepository = societyRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ResidentDto?> GetByIdAsync(Guid id)
    {
        var resident = await _residentRepository.GetByIdWithDetailsAsync(id);
        return resident?.ToDto();
    }

    public async Task<ResidentDto?> GetByUserIdAsync(Guid userId)
    {
        var resident = await _residentRepository.GetByUserIdAsync(userId);
        return resident?.ToDto();
    }

    public async Task<IEnumerable<ResidentDto>> GetBySocietyIdAsync(Guid societyId)
    {
        var residents = await _residentRepository.GetBySocietyIdAsync(societyId);
        return residents.Select(r => r.ToDto());
    }

    public async Task<IEnumerable<ResidentDto>> GetByUnitIdAsync(Guid unitId)
    {
        var residents = await _residentRepository.GetByUnitIdAsync(unitId);
        return residents.Select(r => r.ToDto());
    }

    public async Task<PagedResult<ResidentDto>> GetPagedAsync(Guid? societyId, PaginationParams pagination)
    {
        var query = _residentRepository.Query()
            .Where(r => !societyId.HasValue || r.SocietyId == societyId.Value);

        // Apply search filter
        if (!string.IsNullOrEmpty(pagination.SearchTerm))
        {
            var searchTerm = pagination.SearchTerm.ToLower();
            query = query.Where(r =>
                r.Unit.UnitNumber.ToLower().Contains(searchTerm));
        }

        // Apply sorting
        query = pagination.SortBy?.ToLower() switch
        {
            "unitnumber" => pagination.SortDescending 
                ? query.OrderByDescending(r => r.Unit.UnitNumber) 
                : query.OrderBy(r => r.Unit.UnitNumber),
            "createdat" => pagination.SortDescending 
                ? query.OrderByDescending(r => r.CreatedAt) 
                : query.OrderBy(r => r.CreatedAt),
            "status" => pagination.SortDescending 
                ? query.OrderByDescending(r => r.Status) 
                : query.OrderBy(r => r.Status),
            _ => query.OrderBy(r => r.Unit.Building.Name).ThenBy(r => r.Unit.UnitNumber)
        };

        var totalCount = query.Count();
        var items = query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToList();

        return new PagedResult<ResidentDto>(
            items.Select(r => r.ToDto()).ToList(),
            totalCount,
            pagination.PageNumber,
            pagination.PageSize);
    }

    public async Task<IEnumerable<ResidentDto>> GetPendingApprovalsAsync(Guid societyId)
    {
        var residents = await _residentRepository.GetPendingApprovalsAsync(societyId);
        return residents.Select(r => r.ToDto());
    }

    public async Task<ResidentDto> CreateAsync(CreateResidentDto dto, Guid createdBy)
    {
        // Validate society exists
        var society = await _societyRepository.GetByIdAsync(dto.SocietyId);
        if (society == null)
            throw new NotFoundException("Society", dto.SocietyId);

        // Validate unit exists
        var unit = await _unitRepository.GetByIdAsync(dto.UnitId);
        if (unit == null)
            throw new NotFoundException("Unit", dto.UnitId);

        // Check if user is already a resident
        if (await _residentRepository.ExistsByUserIdAsync(createdBy))
        {
            throw new DuplicateException("User is already registered as a resident");
        }

        var resident = new Resident
        {
            UserId = createdBy, // Temporary - should be created via Auth service
            SocietyId = dto.SocietyId,
            UnitId = dto.UnitId,
            ResidentType = dto.ResidentType,
            MoveInDate = dto.MoveInDate ?? DateTime.UtcNow,
            EmergencyContactName = dto.EmergencyContactName,
            EmergencyContactPhone = dto.EmergencyContactPhone,
            VehicleCount = dto.VehicleCount,
            FamilyMemberCount = dto.FamilyMemberCount,
            IsPrimaryResident = dto.IsPrimaryResident,
            Status = ResidentStatus.Pending,
            Notes = dto.Notes,
            CreatedBy = createdBy
        };

        await _residentRepository.AddAsync(resident);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Resident created for unit {UnitId} by {CreatedBy}", dto.UnitId, createdBy);
        
        var createdResident = await _residentRepository.GetByIdWithDetailsAsync(resident.Id);
        return createdResident!.ToDto();
    }

    public async Task<ResidentDto> UpdateAsync(Guid id, UpdateResidentDto dto, Guid updatedBy)
    {
        var resident = await _residentRepository.GetByIdWithDetailsAsync(id);
        if (resident == null)
            throw new NotFoundException("Resident", id);

        // Update unit if changed
        if (dto.UnitId.HasValue && dto.UnitId.Value != resident.UnitId)
        {
            var unit = await _unitRepository.GetByIdAsync(dto.UnitId.Value);
            if (unit == null)
                throw new NotFoundException("Unit", dto.UnitId.Value);
            resident.UnitId = dto.UnitId.Value;
        }

        if (dto.ResidentType.HasValue)
            resident.ResidentType = dto.ResidentType.Value;
        if (dto.MoveInDate.HasValue)
            resident.MoveInDate = dto.MoveInDate.Value;
        if (dto.MoveOutDate.HasValue)
            resident.MoveOutDate = dto.MoveOutDate.Value;
        if (dto.EmergencyContactName != null)
            resident.EmergencyContactName = dto.EmergencyContactName;
        if (dto.EmergencyContactPhone != null)
            resident.EmergencyContactPhone = dto.EmergencyContactPhone;
        if (dto.VehicleCount.HasValue)
            resident.VehicleCount = dto.VehicleCount.Value;
        if (dto.FamilyMemberCount.HasValue)
            resident.FamilyMemberCount = dto.FamilyMemberCount.Value;
        if (dto.IsPrimaryResident.HasValue)
            resident.IsPrimaryResident = dto.IsPrimaryResident.Value;
        if (dto.Notes != null)
            resident.Notes = dto.Notes;
        if (dto.IsActive.HasValue)
            resident.IsActive = dto.IsActive.Value;

        resident.UpdatedBy = updatedBy;
        _residentRepository.Update(resident);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Resident updated: {ResidentId} by {UpdatedBy}", id, updatedBy);
        return resident.ToDto();
    }

    public async Task<ResidentDto> ApproveAsync(Guid id, bool approve, Guid approvedBy, string? notes = null)
    {
        var resident = await _residentRepository.GetByIdWithDetailsAsync(id);
        if (resident == null)
            throw new NotFoundException("Resident", id);

        if (resident.Status != ResidentStatus.Pending)
            throw new BusinessRuleException("Resident is not in pending status");

        resident.Status = approve ? ResidentStatus.Approved : ResidentStatus.Rejected;
        resident.ApprovedAt = DateTime.UtcNow;
        resident.ApprovedBy = approvedBy;
        
        if (!string.IsNullOrEmpty(notes))
            resident.Notes = notes;

        // Mark unit as occupied if approved
        if (approve)
        {
            var unit = await _unitRepository.GetByIdAsync(resident.UnitId);
            if (unit != null)
            {
                unit.IsOccupied = true;
                _unitRepository.Update(unit);
            }
        }

        _residentRepository.Update(resident);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Resident {Action}: {ResidentId} by {ApprovedBy}", 
            approve ? "approved" : "rejected", id, approvedBy);
        
        return resident.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid deletedBy)
    {
        var resident = await _residentRepository.GetByIdAsync(id);
        if (resident == null)
            throw new NotFoundException("Resident", id);

        resident.Status = ResidentStatus.Deactivated;
        resident.MoveOutDate = DateTime.UtcNow;
        _residentRepository.SoftDelete(resident, deletedBy);

        // Update unit occupancy
        var unit = await _unitRepository.GetByIdAsync(resident.UnitId);
        if (unit != null)
        {
            var remainingResidents = await _residentRepository.GetByUnitIdAsync(unit.Id);
            if (!remainingResidents.Any(r => r.Id != id && r.IsActive))
            {
                unit.IsOccupied = false;
                _unitRepository.Update(unit);
            }
        }

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Resident deactivated: {ResidentId} by {DeletedBy}", id, deletedBy);
        return true;
    }
}
