using SBRS.Application.Features.AgeCategories.DTOs;
using SBRS.Application.Features.AgeCategoryGroups.Mappings;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.AgeCategories.Mappings;

public static class AgeCategoryMappings
{
    public static AgeCategoryDto ToDto(this AgeCategoryEntity c) =>
        new(c.Id, c.ArName, c.EnName, c.From, c.To,
            c.AgeCategoryGroupId, c.AgeCategoryGroup.ToDto());
}
