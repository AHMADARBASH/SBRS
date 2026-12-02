using SBRS.Application.Features.Facilities.DTOs;
using SBRS.Application.Features.StaffTypes.DTOs;

namespace SBRS.Application.Features.Staff.DTOs;

public sealed record StaffDto(
    Guid Id,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    DateOnly? BirthDate,
    bool IsActive,
    StaffTypeDto StaffType,
    FacilityDto Facility);
