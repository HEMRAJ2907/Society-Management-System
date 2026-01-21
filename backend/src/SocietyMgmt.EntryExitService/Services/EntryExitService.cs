using Microsoft.EntityFrameworkCore;
using SocietyMgmt.EntryExitService.Data;
using SocietyMgmt.Shared.DTOs.Common;
using SocietyMgmt.Shared.DTOs.EntryExit;
using SocietyMgmt.Shared.Entities;
using SocietyMgmt.Shared.Exceptions;
using SocietyMgmt.Shared.Interfaces;
using SocietyMgmt.Shared.Mappings;

namespace SocietyMgmt.EntryExitService.Services;

/// <summary>
/// Interface for Entry/Exit service operations.
/// </summary>
public interface IEntryExitService
{
    Task<EntryExitLogDto?> GetByIdAsync(Guid id);
    Task<PagedResult<EntryExitLogDto>> GetLogsAsync(EntryExitFilterDto filter);
    Task<IEnumerable<EntryExitLogDto>> GetByResidentIdAsync(Guid residentId, int limit = 10);
    Task<EntryExitLogDto> CheckInAsync(CheckInDto dto, Guid verifiedBy);
    Task<EntryExitLogDto> CheckOutAsync(CheckOutDto dto, Guid verifiedBy);
    Task<EntryExitSummaryDto> GetSummaryAsync(Guid societyId);
    Task<bool> IsResidentInsideAsync(Guid residentId);
}

/// <summary>
/// Entry/Exit service implementation.
/// </summary>
public class EntryExitService : IEntryExitService
{
    private readonly EntryExitDbContext _context;
    private readonly ILogger<EntryExitService> _logger;

    public EntryExitService(EntryExitDbContext context, ILogger<EntryExitService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<EntryExitLogDto?> GetByIdAsync(Guid id)
    {
        var log = await _context.EntryExitLogs.FindAsync(id);
        return log?.ToDto();
    }

    public async Task<PagedResult<EntryExitLogDto>> GetLogsAsync(EntryExitFilterDto filter)
    {
        var query = _context.EntryExitLogs.AsQueryable();

        // Apply filters
        if (filter.SocietyId.HasValue)
            query = query.Where(l => l.SocietyId == filter.SocietyId.Value);

        if (filter.ResidentId.HasValue)
            query = query.Where(l => l.ResidentId == filter.ResidentId.Value);

        if (filter.LogType.HasValue)
            query = query.Where(l => l.LogType == filter.LogType.Value);

        if (filter.FromDate.HasValue)
            query = query.Where(l => l.Timestamp >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(l => l.Timestamp <= filter.ToDate.Value);

        if (!string.IsNullOrEmpty(filter.GateName))
            query = query.Where(l => l.GateName == filter.GateName);

        // Order by timestamp descending (most recent first)
        query = query.OrderByDescending(l => l.Timestamp);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<EntryExitLogDto>(
            items.Select(l => l.ToDto()).ToList(),
            totalCount,
            filter.PageNumber,
            filter.PageSize);
    }

    public async Task<IEnumerable<EntryExitLogDto>> GetByResidentIdAsync(Guid residentId, int limit = 10)
    {
        var logs = await _context.EntryExitLogs
            .Where(l => l.ResidentId == residentId)
            .OrderByDescending(l => l.Timestamp)
            .Take(limit)
            .ToListAsync();

        return logs.Select(l => l.ToDto());
    }

    public async Task<EntryExitLogDto> CheckInAsync(CheckInDto dto, Guid verifiedBy)
    {
        // Check if resident is not already inside
        var lastLog = await _context.EntryExitLogs
            .Where(l => l.ResidentId == dto.ResidentId)
            .OrderByDescending(l => l.Timestamp)
            .FirstOrDefaultAsync();

        if (lastLog != null && lastLog.LogType == EntryExitType.Entry)
        {
            throw new BusinessRuleException("Resident has already checked in. Please check out first.");
        }

        var log = dto.ToEntity();
        log.VerifiedBy = verifiedBy;
        log.CreatedBy = verifiedBy;

        await _context.EntryExitLogs.AddAsync(log);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Check-in recorded for resident {ResidentId} at {Timestamp}", 
            dto.ResidentId, log.Timestamp);

        return log.ToDto();
    }

    public async Task<EntryExitLogDto> CheckOutAsync(CheckOutDto dto, Guid verifiedBy)
    {
        // Check if resident is currently inside
        var lastLog = await _context.EntryExitLogs
            .Where(l => l.ResidentId == dto.ResidentId)
            .OrderByDescending(l => l.Timestamp)
            .FirstOrDefaultAsync();

        if (lastLog == null || lastLog.LogType == EntryExitType.Exit)
        {
            throw new BusinessRuleException("Resident has not checked in. Please check in first.");
        }

        var log = dto.ToEntity();
        log.VerifiedBy = verifiedBy;
        log.CreatedBy = verifiedBy;

        await _context.EntryExitLogs.AddAsync(log);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Check-out recorded for resident {ResidentId} at {Timestamp}", 
            dto.ResidentId, log.Timestamp);

        return log.ToDto();
    }

    public async Task<EntryExitSummaryDto> GetSummaryAsync(Guid societyId)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);

        // Get today's statistics
        var todayLogs = await _context.EntryExitLogs
            .Where(l => l.SocietyId == societyId && l.Timestamp >= today && l.Timestamp < tomorrow)
            .ToListAsync();

        var todayEntries = todayLogs.Count(l => l.LogType == EntryExitType.Entry);
        var todayExits = todayLogs.Count(l => l.LogType == EntryExitType.Exit);

        // Calculate current inside count
        // Get all residents who have more entries than exits
        var residentLogs = await _context.EntryExitLogs
            .Where(l => l.SocietyId == societyId)
            .GroupBy(l => l.ResidentId)
            .Select(g => new
            {
                ResidentId = g.Key,
                LastLog = g.OrderByDescending(l => l.Timestamp).FirstOrDefault()
            })
            .ToListAsync();

        var currentInsideCount = residentLogs.Count(r => r.LastLog?.LogType == EntryExitType.Entry);

        // Get last entry and exit times
        var lastEntry = await _context.EntryExitLogs
            .Where(l => l.SocietyId == societyId && l.LogType == EntryExitType.Entry)
            .OrderByDescending(l => l.Timestamp)
            .Select(l => l.Timestamp)
            .FirstOrDefaultAsync();

        var lastExit = await _context.EntryExitLogs
            .Where(l => l.SocietyId == societyId && l.LogType == EntryExitType.Exit)
            .OrderByDescending(l => l.Timestamp)
            .Select(l => l.Timestamp)
            .FirstOrDefaultAsync();

        // Get recent logs
        var recentLogs = await _context.EntryExitLogs
            .Where(l => l.SocietyId == societyId)
            .OrderByDescending(l => l.Timestamp)
            .Take(10)
            .ToListAsync();

        return new EntryExitSummaryDto
        {
            TotalEntries = todayEntries,
            TotalExits = todayExits,
            CurrentInsideCount = currentInsideCount,
            LastEntryTime = lastEntry == default ? null : lastEntry,
            LastExitTime = lastExit == default ? null : lastExit,
            RecentLogs = recentLogs.Select(l => l.ToDto()).ToList()
        };
    }

    public async Task<bool> IsResidentInsideAsync(Guid residentId)
    {
        var lastLog = await _context.EntryExitLogs
            .Where(l => l.ResidentId == residentId)
            .OrderByDescending(l => l.Timestamp)
            .FirstOrDefaultAsync();

        return lastLog?.LogType == EntryExitType.Entry;
    }
}
