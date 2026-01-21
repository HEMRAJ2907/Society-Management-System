using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocietyMgmt.Shared.DTOs.Common;
using SocietyMgmt.Shared.DTOs.Society;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.SocietyService.Services;
using System.Security.Claims;

namespace SocietyMgmt.SocietyService.Controllers;

/// <summary>
/// Society management controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SocietiesController : ControllerBase
{
    private readonly ISocietyService _societyService;
    private readonly ILogger<SocietiesController> _logger;

    public SocietiesController(ISocietyService societyService, ILogger<SocietiesController> logger)
    {
        _societyService = societyService;
        _logger = logger;
    }

    /// <summary>
    /// Get all societies with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<SocietyDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination)
    {
        var result = await _societyService.GetPagedAsync(pagination);
        return Ok(ApiResponse<PagedResult<SocietyDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get society by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<SocietyDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<SocietyDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var society = await _societyService.GetByIdAsync(id);
        if (society == null)
            return NotFound(ApiResponse<SocietyDto>.NotFoundResponse("Society not found"));
        return Ok(ApiResponse<SocietyDto>.SuccessResponse(society));
    }

    /// <summary>
    /// Get society by code
    /// </summary>
    [HttpGet("code/{code}")]
    [ProducesResponseType(typeof(ApiResponse<SocietyDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<SocietyDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCode(string code)
    {
        var society = await _societyService.GetByCodeAsync(code);
        if (society == null)
            return NotFound(ApiResponse<SocietyDto>.NotFoundResponse("Society not found"));
        return Ok(ApiResponse<SocietyDto>.SuccessResponse(society));
    }

    /// <summary>
    /// Create a new society
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<SocietyDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<SocietyDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateSocietyDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<SocietyDto>.FailureResponse("User not authenticated"));

        var society = await _societyService.CreateAsync(request, userId.Value);
        return CreatedAtAction(nameof(GetById), new { id = society.Id },
            ApiResponse<SocietyDto>.SuccessResponse(society, "Society created successfully"));
    }

    /// <summary>
    /// Update a society
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin}")]
    [ProducesResponseType(typeof(ApiResponse<SocietyDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<SocietyDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSocietyDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<SocietyDto>.FailureResponse("User not authenticated"));

        var society = await _societyService.UpdateAsync(id, request, userId.Value);
        return Ok(ApiResponse<SocietyDto>.SuccessResponse(society, "Society updated successfully"));
    }

    /// <summary>
    /// Delete a society (soft delete)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.SuperAdmin)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse.FailureResponse("User not authenticated"));

        await _societyService.DeleteAsync(id, userId.Value);
        return Ok(ApiResponse.SuccessResponse("Society deleted successfully"));
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
