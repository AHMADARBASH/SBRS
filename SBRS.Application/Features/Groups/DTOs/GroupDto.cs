using SBRS.Application.Features.Facilities.DTOs;

namespace SBRS.Application.Features.Groups.DTOs;

public sealed record GroupDto(
    Guid Id,
    string ArName,
    string EnName,
    int MemberCount,
    FacilityDto Facility);
