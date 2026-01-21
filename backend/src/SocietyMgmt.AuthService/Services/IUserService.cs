using SocietyMgmt.Shared.DTOs.Auth;
using SocietyMgmt.Shared.DTOs.Common;

namespace SocietyMgmt.AuthService.Services;

/// <summary>
/// Interface for user service operations.
/// </summary>
public interface IUserService
{
    Task<UserDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<PagedResult<UserDto>> GetPagedAsync(PaginationParams pagination);
    Task<UserDto> CreateAsync(CreateUserDto dto, Guid createdBy);
    Task<UserDto> UpdateAsync(Guid id, UpdateUserDto dto, Guid updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid deletedBy);
    Task<bool> AssignRolesAsync(Guid userId, List<Guid> roleIds, Guid assignedBy);
    Task<IEnumerable<RoleDto>> GetAllRolesAsync();
}
