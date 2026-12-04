using SBRS.Application.Features.FacilityCapabilities.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.FacilityCapabilities.Mappings;

public static class FacilityCapabilityMappings
{
    public static FacilityCapabilityDto ToDto(this FacilityCapabilityEntity c) =>
        new(c.Id, c.ArName, c.EnName, c.Code);
}
