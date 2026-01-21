using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocietyMgmt.EntryExitService.Services;
using SocietyMgmt.Shared.DTOs.Common;
using SocietyMgmt.Shared.DTOs.EntryExit;
using SocietyMgmt.Shared.Entities;
using System.Security.Claims;

namespace SocietyMgmt.EntryExitService.Controllers;

/// <summary>
/// Entry/Exit management controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EntryExitController : ControllerBase
{
    private readonly IEntryExitService _entryExitService;
    private readonly ILogger<EntryExitController> _logger;

    public EntryExitController(IEntryExitService entryExitService, ILogger<EntryExitController> logger)
    {
        _entryExitService = entryExitService;
        _logger = logger;
    }

    /// <summary>
    /// Get entry/exit logs with filtering and pagination
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<EntryExitLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLogs([FromQuery] EntryExitFilterDto filter)
    {
        var result = await _entryExitService.GetLogsAsync(filter);
        return Ok(ApiResponse<PagedResult<EntryExitLogDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// Get entry/exit log by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<EntryExitLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<EntryExitLogDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var log = await _entryExitService.GetByIdAsync(id);
        if (log == null)
            return NotFound(ApiResponse<EntryExitLogDto>.NotFoundResponse("Log not found"));
        return Ok(ApiResponse<EntryExitLogDto>.SuccessResponse(log));
    }

    /// <summary>
    /// Get logs for a specific resident
    /// </summary>
    [HttpGet("resident/{residentId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<EntryExitLogDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByResident(Guid residentId, [FromQuery] int limit = 10)
    {
        var logs = await _entryExitService.GetByResidentIdAsync(residentId, limit);
        return Ok(ApiResponse<IEnumerable<EntryExitLogDto>>.SuccessResponse(logs));
    }

    /// <summary>
    /// Get summary statistics for a society
    /// </summary>
    [HttpGet("summary/{societyId:guid}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.SuperAdmin},{RoleNames.Guard}")]
    [ProducesResponseType(typeof(ApiResponse<EntryExitSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(Guid societyId)
    {
        var summary = await _entryExitService.GetSummaryAsync(societyId);
        return Ok(ApiResponse<EntryExitSummaryDto>.SuccessResponse(summary));
    }

    /// <summary>
    /// Check if resident is currently inside
    /// </summary>
    [HttpGet("status/{residentId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetResidentStatus(Guid residentId)
    {
        var isInside = await _entryExitService.IsResidentInsideAsync(residentId);
        return Ok(ApiResponse<bool>.SuccessResponse(isInside));
    }

    /// <summary>
    /// Record check-in
    /// </summary>
    [HttpPost("check-in")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Guard},{RoleNames.Resident}")]
    [ProducesResponseType(typeof(ApiResponse<EntryExitLogDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<EntryExitLogDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CheckIn([FromBody] CheckInDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<EntryExitLogDto>.FailureResponse("User not authenticated"));

        var log = await _entryExitService.CheckInAsync(request, userId.Value);
        return CreatedAtAction(nameof(GetById), new { id = log.Id },
            ApiResponse<EntryExitLogDto>.SuccessResponse(log, "Check-in recorded successfully"));
    }

    /// <summary>
    /// Record check-out
    /// </summary>
    [HttpPost("check-out")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Guard},{RoleNames.Resident}")]
    [ProducesResponseType(typeof(ApiResponse<EntryExitLogDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<EntryExitLogDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CheckOut([FromBody] CheckOutDto request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(ApiResponse<EntryExitLogDto>.FailureResponse("User not authenticated"));

        var log = await _entryExitService.CheckOutAsync(request, userId.Value);
        return CreatedAtAction(nameof(GetById), new { id = log.Id },
            ApiResponse<EntryExitLogDto>.SuccessResponse(log, "Check-out recorded successfully"));
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
