using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.Shared.DTOs.EntryExit;

/// <summary>
/// DTO for entry/exit log information
/// </summary>
public class EntryExitLogDto
{
    public Guid Id { get; set; }
    public Guid ResidentId { get; set; }
    public string ResidentName { get; set; } = string.Empty;
    public string? ResidentEmail { get; set; }
    public string? UnitNumber { get; set; }
    public string? BuildingName { get; set; }
    
    public Guid SocietyId { get; set; }
    public string? SocietyName { get; set; }
    
    public EntryExitType LogType { get; set; }
    public string LogTypeDisplay => LogType.ToString();
    
    public DateTime Timestamp { get; set; }
    public string? GateName { get; set; }
    
    public VerificationMethod VerificationMethod { get; set; }
    public string VerificationMethodDisplay => VerificationMethod.ToString();
    
    public string? Purpose { get; set; }
    public string? VehicleNumber { get; set; }
    public int AccompanyingPersons { get; set; }
    public string? Notes { get; set; }
    
    public Guid? VerifiedBy { get; set; }
    public string? VerifiedByName { get; set; }
    
    public string? PhotoUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for creating a check-in record
/// </summary>
public class CheckInDto
{
    public Guid ResidentId { get; set; }
    public Guid SocietyId { get; set; }
    public string? GateName { get; set; }
    public VerificationMethod VerificationMethod { get; set; } = VerificationMethod.Manual;
    public string? Purpose { get; set; }
    public string? VehicleNumber { get; set; }
    public int AccompanyingPersons { get; set; } = 0;
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for creating a check-out record
/// </summary>
public class CheckOutDto
{
    public Guid ResidentId { get; set; }
    public Guid SocietyId { get; set; }
    public string? GateName { get; set; }
    public VerificationMethod VerificationMethod { get; set; } = VerificationMethod.Manual;
    public string? Purpose { get; set; }
    public string? VehicleNumber { get; set; }
    public int AccompanyingPersons { get; set; } = 0;
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for filtering entry/exit logs
/// </summary>
public class EntryExitFilterDto
{
    public Guid? SocietyId { get; set; }
    public Guid? ResidentId { get; set; }
    public EntryExitType? LogType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? GateName { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>
/// DTO for entry/exit summary statistics
/// </summary>
public class EntryExitSummaryDto
{
    public int TotalEntries { get; set; }
    public int TotalExits { get; set; }
    public int CurrentInsideCount { get; set; }
    public DateTime? LastEntryTime { get; set; }
    public DateTime? LastExitTime { get; set; }
    public List<EntryExitLogDto> RecentLogs { get; set; } = new();
}
