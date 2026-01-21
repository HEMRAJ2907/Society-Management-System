using Microsoft.EntityFrameworkCore;
using SocietyMgmt.AuthService.Data;
using SocietyMgmt.AuthService.Repositories;
using SocietyMgmt.Shared.DTOs.Auth;
using SocietyMgmt.Shared.DTOs.Common;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.Shared.Exceptions;
using SocietyMgmt.Shared.Interfaces;
using SocietyMgmt.Shared.Mappings;

namespace SocietyMgmt.AuthService.Services;

/// <summary>
/// User service implementation.
/// Handles user CRUD operations and role management.
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuthDbContext _context;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IUnitOfWork unitOfWork,
        AuthDbContext context,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _unitOfWork = unitOfWork;
        _context = context;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        var user = await _userRepository.GetByIdWithRolesAsync(id);
        return user?.ToDto();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _userRepository.GetAllWithRolesAsync();
        return users.Select(u => u.ToDto());
    }

    /// <inheritdoc />
    public async Task<PagedResult<UserDto>> GetPagedAsync(PaginationParams pagination)
    {
        var query = _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Where(u => !u.IsDeleted)
            .AsQueryable();

        // Apply search filter
        if (!string.IsNullOrEmpty(pagination.SearchTerm))
        {
            var searchTerm = pagination.SearchTerm.ToLower();
            query = query.Where(u =>
                u.Email.ToLower().Contains(searchTerm) ||
                u.FirstName.ToLower().Contains(searchTerm) ||
                u.LastName.ToLower().Contains(searchTerm));
        }

        // Apply sorting
        query = pagination.SortBy?.ToLower() switch
        {
            "email" => pagination.SortDescending ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
            "createdat" => pagination.SortDescending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
            _ => query.OrderBy(u => u.FirstName).ThenBy(u => u.LastName)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResult<UserDto>(
            items.Select(u => u.ToDto()).ToList(),
            totalCount,
            pagination.PageNumber,
            pagination.PageSize);
    }

    /// <inheritdoc />
    public async Task<UserDto> CreateAsync(CreateUserDto dto, Guid createdBy)
    {
        // Check if email exists
        if (await _userRepository.ExistsByEmailAsync(dto.Email))
        {
            throw new DuplicateException("User", "Email", dto.Email);
        }

        var user = new User
        {
            Email = dto.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            CreatedBy = createdBy,
            IsEmailVerified = true // Admin-created users are pre-verified
        };

        await _userRepository.AddAsync(user);

        // Assign roles if provided
        if (dto.RoleIds != null && dto.RoleIds.Any())
        {
            var roles = await _roleRepository.GetByIdsAsync(dto.RoleIds);
            foreach (var role in roles)
            {
                user.UserRoles.Add(new UserRole
                {
                    UserId = user.Id,
                    RoleId = role.Id,
                    AssignedBy = createdBy
                });
            }
        }

        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation("User created: {Email} by {CreatedBy}", dto.Email, createdBy);

        return user.ToDto();
    }

    /// <inheritdoc />
    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserDto dto, Guid updatedBy)
    {
        var user = await _userRepository.GetByIdWithRolesAsync(id);
        if (user == null)
            throw new NotFoundException("User", id);

        // Update properties if provided
        if (!string.IsNullOrEmpty(dto.FirstName))
            user.FirstName = dto.FirstName;
        if (!string.IsNullOrEmpty(dto.LastName))
            user.LastName = dto.LastName;
        if (dto.PhoneNumber != null)
            user.PhoneNumber = dto.PhoneNumber;
        if (!string.IsNullOrEmpty(dto.ProfilePictureUrl))
            user.ProfilePictureUrl = dto.ProfilePictureUrl;
        if (dto.IsActive.HasValue)
            user.IsActive = dto.IsActive.Value;

        user.UpdatedBy = updatedBy;
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("User updated: {UserId} by {UpdatedBy}", id, updatedBy);
        return user.ToDto();
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id, Guid deletedBy)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            throw new NotFoundException("User", id);

        _userRepository.SoftDelete(user, deletedBy);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("User deleted: {UserId} by {DeletedBy}", id, deletedBy);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> AssignRolesAsync(Guid userId, List<Guid> roleIds, Guid assignedBy)
    {
        var user = await _userRepository.GetByIdWithRolesAsync(userId);
        if (user == null)
            throw new NotFoundException("User", userId);

        // Remove existing roles
        _context.UserRoles.RemoveRange(user.UserRoles);

        // Add new roles
        var roles = await _roleRepository.GetByIdsAsync(roleIds);
        foreach (var role in roles)
        {
            _context.UserRoles.Add(new UserRole
            {
                UserId = userId,
                RoleId = role.Id,
                AssignedBy = assignedBy
            });
        }

        await _unitOfWork.SaveChangesAsync();
        _logger.LogInformation("Roles updated for user: {UserId} by {AssignedBy}", userId, assignedBy);
        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
    {
        var roles = await _roleRepository.GetAllAsync();
        return roles.Select(r => r.ToDto());
    }
}
