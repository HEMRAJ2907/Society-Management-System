namespace SocietyMgmt.Shared.DTOs.Dashboard;

/// <summary>
/// DTO for admin dashboard statistics
/// </summary>
public class AdminDashboardDto
{
    public int TotalSocieties { get; set; }
    public int TotalResidents { get; set; }
    public int TotalActiveResidents { get; set; }
    public int PendingApprovals { get; set; }
    public int TodayEntries { get; set; }
    public int TodayExits { get; set; }
    public int CurrentInsideCount { get; set; }
    public List<RecentActivityDto> RecentActivities { get; set; } = new();
    public List<SocietyStatsDto> SocietyStats { get; set; } = new();
}

/// <summary>
/// DTO for resident dashboard
/// </summary>
public class ResidentDashboardDto
{
    public string ResidentName { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public string BuildingName { get; set; } = string.Empty;
    public string SocietyName { get; set; } = string.Empty;
    public int TotalEntriesThisMonth { get; set; }
    public int TotalExitsThisMonth { get; set; }
    public DateTime? LastEntry { get; set; }
    public DateTime? LastExit { get; set; }
    public bool IsCurrentlyInside { get; set; }
    public List<RecentActivityDto> RecentActivities { get; set; } = new();
}

/// <summary>
/// DTO for recent activity
/// </summary>
public class RecentActivityDto
{
    public Guid Id { get; set; }
    public string ActivityType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? PerformedBy { get; set; }
}

/// <summary>
/// DTO for society statistics
/// </summary>
public class SocietyStatsDto
{
    public Guid SocietyId { get; set; }
    public string SocietyName { get; set; } = string.Empty;
    public int TotalResidents { get; set; }
    public int TotalUnits { get; set; }
    public int OccupiedUnits { get; set; }
    public double OccupancyRate => TotalUnits > 0 ? (double)OccupiedUnits / TotalUnits * 100 : 0;
}
