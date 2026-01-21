using SocietyMgmt.Shared.DTOs.Common;
using SocietyMgmt.Shared.DTOs.Society;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.Shared.Exceptions;
using SocietyMgmt.Shared.Interfaces;
using SocietyMgmt.Shared.Mappings;
using SocietyMgmt.SocietyService.Repositories;

namespace SocietyMgmt.SocietyService.Services;

/// <summary>
/// Interface for Society service operations.
/// </summary>
public interface ISocietyService
{
    Task<SocietyDto?> GetByIdAsync(Guid id);
    Task<SocietyDto?> GetByCodeAsync(string code);
    Task<IEnumerable<SocietyDto>> GetAllAsync();
    Task<PagedResult<SocietyDto>> GetPagedAsync(PaginationParams pagination);
    Task<SocietyDto> CreateAsync(CreateSocietyDto dto, Guid createdBy);
    Task<SocietyDto> UpdateAsync(Guid id, UpdateSocietyDto dto, Guid updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid deletedBy);
}

/// <summary>
/// Society service implementation.
/// </summary>
public class SocietyService : ISocietyService
{
    private readonly ISocietyRepository _societyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<SocietyService> _logger;

    public SocietyService(
        ISocietyRepository societyRepository,
        IUnitOfWork unitOfWork,
        ILogger<SocietyService> logger)
    {
        _societyRepository = societyRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<SocietyDto?> GetByIdAsync(Guid id)
    {
        var society = await _societyRepository.GetByIdWithBuildingsAsync(id);
        return society?.ToDto();
    }

    public async Task<SocietyDto?> GetByCodeAsync(string code)
    {
        var society = await _societyRepository.GetByCodeAsync(code);
        return society?.ToDto();
    }

    public async Task<IEnumerable<SocietyDto>> GetAllAsync()
    {
        var societies = await _societyRepository.GetAllAsync();
        return societies.Select(s => s.ToDto());
    }

    public async Task<PagedResult<SocietyDto>> GetPagedAsync(PaginationParams pagination)
    {
        var query = _societyRepository.Query();

        // Apply search filter
        if (!string.IsNullOrEmpty(pagination.SearchTerm))
        {
            var searchTerm = pagination.SearchTerm.ToLower();
            query = query.Where(s =>
                s.Name.ToLower().Contains(searchTerm) ||
                s.Code.ToLower().Contains(searchTerm) ||
                s.City.ToLower().Contains(searchTerm));
        }

        // Apply sorting
        query = pagination.SortBy?.ToLower() switch
        {
            "code" => pagination.SortDescending ? query.OrderByDescending(s => s.Code) : query.OrderBy(s => s.Code),
            "city" => pagination.SortDescending ? query.OrderByDescending(s => s.City) : query.OrderBy(s => s.City),
            "createdat" => pagination.SortDescending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt),
            _ => query.OrderBy(s => s.Name)
        };

        var totalCount = query.Count();
        var items = query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToList();

        return new PagedResult<SocietyDto>(
            items.Select(s => s.ToDto()).ToList(),
            totalCount,
            pagination.PageNumber,
            pagination.PageSize);
    }

    public async Task<SocietyDto> CreateAsync(CreateSocietyDto dto, Guid createdBy)
    {
        // Check if code already exists
        if (await _societyRepository.ExistsByCodeAsync(dto.Code))
        {
            throw new DuplicateException("Society", "Code", dto.Code);
        }

        var society = dto.ToEntity();
        society.CreatedBy = createdBy;

        await _societyRepository.AddAsync(society);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Society created: {SocietyCode} by {CreatedBy}", dto.Code, createdBy);
        return society.ToDto();
    }

    public async Task<SocietyDto> UpdateAsync(Guid id, UpdateSocietyDto dto, Guid updatedBy)
    {
        var society = await _societyRepository.GetByIdAsync(id);
        if (society == null)
            throw new NotFoundException("Society", id);

        // Update properties if provided
        if (!string.IsNullOrEmpty(dto.Name))
            society.Name = dto.Name;
        if (!string.IsNullOrEmpty(dto.Address))
            society.Address = dto.Address;
        if (!string.IsNullOrEmpty(dto.City))
            society.City = dto.City;
        if (!string.IsNullOrEmpty(dto.State))
            society.State = dto.State;
        if (!string.IsNullOrEmpty(dto.Country))
            society.Country = dto.Country;
        if (dto.PostalCode != null)
            society.PostalCode = dto.PostalCode;
        if (dto.PhoneNumber != null)
            society.PhoneNumber = dto.PhoneNumber;
        if (dto.Email != null)
            society.Email = dto.Email;
        if (dto.Website != null)
            society.Website = dto.Website;
        if (!string.IsNullOrEmpty(dto.LogoUrl))
            society.LogoUrl = dto.LogoUrl;
        if (dto.TotalUnits.HasValue)
            society.TotalUnits = dto.TotalUnits.Value;
        if (dto.NumberOfBuildings.HasValue)
            society.NumberOfBuildings = dto.NumberOfBuildings.Value;
        if (dto.Description != null)
            society.Description = dto.Description;
        if (dto.IsActive.HasValue)
            society.IsActive = dto.IsActive.Value;

        society.UpdatedBy = updatedBy;
        _societyRepository.Update(society);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Society updated: {SocietyId} by {UpdatedBy}", id, updatedBy);
        return society.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid deletedBy)
    {
        var society = await _societyRepository.GetByIdAsync(id);
        if (society == null)
            throw new NotFoundException("Society", id);

        _societyRepository.SoftDelete(society, deletedBy);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Society deleted: {SocietyId} by {DeletedBy}", id, deletedBy);
        return true;
    }
}
