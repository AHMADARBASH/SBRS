using SBRS.Application.Features.FacilityCategories.Mappings;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Sectors.Mappings;

public static class SectorMappings
{
    public static SectorDto ToDto(this SectorEntity s) =>
        new(s.Id, s.ArName, s.EnName, s.Code, s.IsActive, s.FacilityCategory.ToDto());
}
