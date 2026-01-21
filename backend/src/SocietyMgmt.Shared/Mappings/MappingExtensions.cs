using SocietyMgmt.Shared.DTOs.Auth;
using SocietyMgmt.Shared.DTOs.Society;
using SocietyMgmt.Shared.DTOs.EntryExit;
using SocietyMgmt.Shared.Entities;

namespace SocietyMgmt.Shared.Mappings;

/// <summary>
/// Static class containing mapping extension methods.
/// Provides manual mapping between entities and DTOs.
/// </summary>
public static class MappingExtensions
{
    #region User Mappings

    /// <summary>
    /// Map User entity to UserDto
    /// </summary>
    public static UserDto ToDto(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            ProfilePictureUrl = user.ProfilePictureUrl,
            IsEmailVerified = user.IsEmailVerified,
            IsActive = user.IsActive,
            LastLoginAt = user.LastLoginAt,
            Roles = user.UserRoles?.Select(ur => ur.Role?.Name ?? string.Empty).ToList() ?? new List<string>()
        };
    }

    /// <summary>
    /// Map CreateUserDto to User entity
    /// </summary>
    public static User ToEntity(this CreateUserDto dto)
    {
        return new User
        {
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber
        };
    }

    #endregion

    #region Role Mappings

    /// <summary>
    /// Map Role entity to RoleDto
    /// </summary>
    public static RoleDto ToDto(this Role role)
    {
        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description
        };
    }

    #endregion

    #region Society Mappings

    /// <summary>
    /// Map Society entity to SocietyDto
    /// </summary>
    public static SocietyDto ToDto(this Society society)
    {
        return new SocietyDto
        {
            Id = society.Id,
            Name = society.Name,
            Code = society.Code,
            Address = society.Address,
            City = society.City,
            State = society.State,
            Country = society.Country,
            PostalCode = society.PostalCode,
            PhoneNumber = society.PhoneNumber,
            Email = society.Email,
            Website = society.Website,
            LogoUrl = society.LogoUrl,
            TotalUnits = society.TotalUnits,
            NumberOfBuildings = society.NumberOfBuildings,
            RegistrationNumber = society.RegistrationNumber,
            EstablishedDate = society.EstablishedDate,
            Description = society.Description,
            IsActive = society.IsActive,
            CreatedAt = society.CreatedAt
        };
    }

    /// <summary>
    /// Map CreateSocietyDto to Society entity
    /// </summary>
    public static Society ToEntity(this CreateSocietyDto dto)
    {
        return new Society
        {
            Name = dto.Name,
            Code = dto.Code.ToUpper(),
            Address = dto.Address,
            City = dto.City,
            State = dto.State,
            Country = dto.Country,
            PostalCode = dto.PostalCode,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            Website = dto.Website,
            TotalUnits = dto.TotalUnits,
            NumberOfBuildings = dto.NumberOfBuildings,
            RegistrationNumber = dto.RegistrationNumber,
            EstablishedDate = dto.EstablishedDate,
            Description = dto.Description
        };
    }

    #endregion

    #region Building Mappings

    /// <summary>
    /// Map Building entity to BuildingDto
    /// </summary>
    public static BuildingDto ToDto(this Building building)
    {
        return new BuildingDto
        {
            Id = building.Id,
            Name = building.Name,
            Code = building.Code,
            NumberOfFloors = building.NumberOfFloors,
            UnitsPerFloor = building.UnitsPerFloor,
            TotalUnits = building.TotalUnits,
            Description = building.Description,
            SocietyId = building.SocietyId,
            SocietyName = building.Society?.Name,
            IsActive = building.IsActive
        };
    }

    /// <summary>
    /// Map CreateBuildingDto to Building entity
    /// </summary>
    public static Building ToEntity(this CreateBuildingDto dto)
    {
        return new Building
        {
            Name = dto.Name,
            Code = dto.Code,
            NumberOfFloors = dto.NumberOfFloors,
            UnitsPerFloor = dto.UnitsPerFloor,
            TotalUnits = dto.NumberOfFloors * dto.UnitsPerFloor,
            Description = dto.Description,
            SocietyId = dto.SocietyId
        };
    }

    #endregion

    #region Unit Mappings

    /// <summary>
    /// Map Unit entity to UnitDto
    /// </summary>
    public static UnitDto ToDto(this Unit unit)
    {
        return new UnitDto
        {
            Id = unit.Id,
            UnitNumber = unit.UnitNumber,
            FloorNumber = unit.FloorNumber,
            UnitType = unit.UnitType,
            AreaInSqFt = unit.AreaInSqFt,
            IsOccupied = unit.IsOccupied,
            BuildingId = unit.BuildingId,
            BuildingName = unit.Building?.Name,
            IsActive = unit.IsActive
        };
    }

    /// <summary>
    /// Map CreateUnitDto to Unit entity
    /// </summary>
    public static Unit ToEntity(this CreateUnitDto dto)
    {
        return new Unit
        {
            UnitNumber = dto.UnitNumber,
            FloorNumber = dto.FloorNumber,
            UnitType = dto.UnitType,
            AreaInSqFt = dto.AreaInSqFt,
            BuildingId = dto.BuildingId
        };
    }

    #endregion

    #region Resident Mappings

    /// <summary>
    /// Map Resident entity to ResidentDto
    /// </summary>
    public static ResidentDto ToDto(this Resident resident)
    {
        return new ResidentDto
        {
            Id = resident.Id,
            UserId = resident.UserId,
            Email = resident.User?.Email ?? string.Empty,
            FirstName = resident.User?.FirstName ?? string.Empty,
            LastName = resident.User?.LastName ?? string.Empty,
            PhoneNumber = resident.User?.PhoneNumber,
            ProfilePictureUrl = resident.User?.ProfilePictureUrl,
            SocietyId = resident.SocietyId,
            SocietyName = resident.Society?.Name,
            UnitId = resident.UnitId,
            UnitNumber = resident.Unit?.UnitNumber,
            BuildingName = resident.Unit?.Building?.Name,
            ResidentType = resident.ResidentType,
            MoveInDate = resident.MoveInDate,
            MoveOutDate = resident.MoveOutDate,
            EmergencyContactName = resident.EmergencyContactName,
            EmergencyContactPhone = resident.EmergencyContactPhone,
            VehicleCount = resident.VehicleCount,
            FamilyMemberCount = resident.FamilyMemberCount,
            IsPrimaryResident = resident.IsPrimaryResident,
            Status = resident.Status,
            ApprovedAt = resident.ApprovedAt,
            Notes = resident.Notes,
            IsActive = resident.IsActive,
            CreatedAt = resident.CreatedAt
        };
    }

    #endregion

    #region EntryExitLog Mappings

    /// <summary>
    /// Map EntryExitLog entity to EntryExitLogDto
    /// </summary>
    public static EntryExitLogDto ToDto(this EntryExitLog log)
    {
        return new EntryExitLogDto
        {
            Id = log.Id,
            ResidentId = log.ResidentId,
            ResidentName = log.Resident?.User?.FullName ?? string.Empty,
            ResidentEmail = log.Resident?.User?.Email,
            UnitNumber = log.Resident?.Unit?.UnitNumber,
            BuildingName = log.Resident?.Unit?.Building?.Name,
            SocietyId = log.SocietyId,
            LogType = log.LogType,
            Timestamp = log.Timestamp,
            GateName = log.GateName,
            VerificationMethod = log.VerificationMethod,
            Purpose = log.Purpose,
            VehicleNumber = log.VehicleNumber,
            AccompanyingPersons = log.AccompanyingPersons,
            Notes = log.Notes,
            VerifiedBy = log.VerifiedBy,
            PhotoUrl = log.PhotoUrl,
            CreatedAt = log.CreatedAt
        };
    }

    /// <summary>
    /// Map CheckInDto to EntryExitLog entity
    /// </summary>
    public static EntryExitLog ToEntity(this CheckInDto dto)
    {
        return new EntryExitLog
        {
            ResidentId = dto.ResidentId,
            SocietyId = dto.SocietyId,
            LogType = EntryExitType.Entry,
            Timestamp = DateTime.UtcNow,
            GateName = dto.GateName,
            VerificationMethod = dto.VerificationMethod,
            Purpose = dto.Purpose,
            VehicleNumber = dto.VehicleNumber,
            AccompanyingPersons = dto.AccompanyingPersons,
            Notes = dto.Notes
        };
    }

    /// <summary>
    /// Map CheckOutDto to EntryExitLog entity
    /// </summary>
    public static EntryExitLog ToEntity(this CheckOutDto dto)
    {
        return new EntryExitLog
        {
            ResidentId = dto.ResidentId,
            SocietyId = dto.SocietyId,
            LogType = EntryExitType.Exit,
            Timestamp = DateTime.UtcNow,
            GateName = dto.GateName,
            VerificationMethod = dto.VerificationMethod,
            Purpose = dto.Purpose,
            VehicleNumber = dto.VehicleNumber,
            AccompanyingPersons = dto.AccompanyingPersons,
            Notes = dto.Notes
        };
    }

    #endregion
}
