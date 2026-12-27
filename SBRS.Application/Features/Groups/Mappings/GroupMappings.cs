using SBRS.Application.Features.Facilities.Mappings;
using SBRS.Application.Features.Groups.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Groups.Mappings;

public static class GroupMappings
{
    public static GroupDto ToDto(this GroupEntity g, int memberCount = 0) =>
        new(g.Id, g.ArName, g.EnName, memberCount, g.Facility.ToDto());
}
