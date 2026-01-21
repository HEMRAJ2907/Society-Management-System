namespace SocietyMgmt.Shared.DTOs.Society;

/// <summary>
/// DTO for building information
/// </summary>
public class BuildingDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int NumberOfFloors { get; set; }
    public int UnitsPerFloor { get; set; }
    public int TotalUnits { get; set; }
    public string? Description { get; set; }
    public Guid SocietyId { get; set; }
    public string? SocietyName { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO for creating a building
/// </summary>
public class CreateBuildingDto
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int NumberOfFloors { get; set; }
    public int UnitsPerFloor { get; set; }
    public string? Description { get; set; }
    public Guid SocietyId { get; set; }
}

/// <summary>
/// DTO for updating a building
/// </summary>
public class UpdateBuildingDto
{
    public string? Name { get; set; }
    public string? Code { get; set; }
    public int? NumberOfFloors { get; set; }
    public int? UnitsPerFloor { get; set; }
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// DTO for unit information
/// </summary>
public class UnitDto
{
    public Guid Id { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public int FloorNumber { get; set; }
    public string? UnitType { get; set; }
    public decimal? AreaInSqFt { get; set; }
    public bool IsOccupied { get; set; }
    public Guid BuildingId { get; set; }
    public string? BuildingName { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO for creating a unit
/// </summary>
public class CreateUnitDto
{
    public string UnitNumber { get; set; } = string.Empty;
    public int FloorNumber { get; set; }
    public string? UnitType { get; set; }
    public decimal? AreaInSqFt { get; set; }
    public Guid BuildingId { get; set; }
}

/// <summary>
/// DTO for updating a unit
/// </summary>
public class UpdateUnitDto
{
    public string? UnitNumber { get; set; }
    public int? FloorNumber { get; set; }
    public string? UnitType { get; set; }
    public decimal? AreaInSqFt { get; set; }
    public bool? IsOccupied { get; set; }
    public bool? IsActive { get; set; }
}
