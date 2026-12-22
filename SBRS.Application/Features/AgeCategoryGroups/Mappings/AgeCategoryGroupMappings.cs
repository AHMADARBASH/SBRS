using SBRS.Application.Features.AgeCategoryGroups.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.AgeCategoryGroups.Mappings;

public static class AgeCategoryGroupMappings
{
    public static AgeCategoryGroupDto ToDto(this AgeCategoryGroupEntity g) =>
        new(g.Id, g.ArName, g.EnName, g.IsActive);
}
