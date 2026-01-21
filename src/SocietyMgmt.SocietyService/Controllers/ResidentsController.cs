using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocietyMgmt.Shared.DTOs.Common;
using SocietyMgmt.Shared.DTOs.Society;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.SocietyService.Services;
using System.Security.Claims;

namespace SocietyMgmt.SocietyService.Controllers;

/// <summary>
/// Resident management controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ResidentsController : ControllerBase
{
    private readonly IResidentService _residentService;
    private readonly ILogger<ResidentsController> _logger;

    public ResidentsController(IResidentService residentService, ILogger<ResidentsController> logger)
    {
        _residentService = residentService;
        _logger = logger;
    }

    /// <summary>
    /// Get all residents with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ResidentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? societyId, [FromQuery] PaginationParams pagination)
    {
        var result = await _residentService.GetPagedAsync(societyId, pagination);
        return Ok(ApiResponse<PagedResult<ResidentDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get resident by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var resident = await _residentService.GetByIdAsync(id);
        if (resident == null)
            return NotFound(ApiResponse<ResidentDto>.NotFoundResponse("Resident not found"));
        return Ok(ApiResponse<ResidentDto>.SuccessResponse(resident));
    }

    /// <summary>
    /// Get current user's resident profile
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentResident()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<ResidentDto>.FailureResponse("User not authenticated"));

        var resident = await _residentService.GetByUserIdAsync(userId.Value);
        if (resident == null)
            return NotFound(ApiResponse<ResidentDto>.NotFoundResponse("Resident profile not found"));
        return Ok(ApiResponse<ResidentDto>.SuccessResponse(resident));
    }

    /// <summary>
    /// Get residents by society
    /// </summary>
    [HttpGet("society/{societyId:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ResidentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBySociety(Guid societyId)
    {
        var residents = await _residentService.GetBySocietyIdAsync(societyId);
        return Ok(ApiResponse<IEnumerable<ResidentDto>>.SuccessResponse(residents));
    }

    /// <summary>
    /// Get pending resident approvals
    /// </summary>
    [HttpGet("pending/{societyId:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ResidentDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPendingApprovals(Guid societyId)
    {
        var residents = await _residentService.GetPendingApprovalsAsync(societyId);
        return Ok(ApiResponse<IEnumerable<ResidentDto>>.SuccessResponse(residents));
    }

    /// <summary>
    /// Create a new resident
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateResidentDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<ResidentDto>.FailureResponse("User not authenticated"));

        var resident = await _residentService.CreateAsync(request, userId.Value);
        return CreatedAtAction(nameof(GetById), new { id = resident.Id },
            ApiResponse<ResidentDto>.SuccessResponse(resident, "Resident created successfully"));
    }

    /// <summary>
    /// Update a resident
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin},{RoleNames.Resident}")]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateResidentDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<ResidentDto>.FailureResponse("User not authenticated"));

        var resident = await _residentService.UpdateAsync(id, request, userId.Value);
        return Ok(ApiResponse<ResidentDto>.SuccessResponse(resident, "Resident updated successfully"));
    }

    /// <summary>
    /// Approve or reject a resident
    /// </summary>
    [HttpPost("{id:guid}/approve")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ResidentDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApproveResidentDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<ResidentDto>.FailureResponse("User not authenticated"));

        var resident = await _residentService.ApproveAsync(id, request.Approve, userId.Value, request.Notes);
        var message = request.Approve ? "Resident approved successfully" : "Resident rejected";
        return Ok(ApiResponse<ResidentDto>.SuccessResponse(resident, message));
    }

    /// <summary>
    /// Deactivate a resident (soft delete)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse.FailureResponse("User not authenticated"));

        await _residentService.DeleteAsync(id, userId.Value);
        return Ok(ApiResponse.SuccessResponse("Resident deactivated successfully"));
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
