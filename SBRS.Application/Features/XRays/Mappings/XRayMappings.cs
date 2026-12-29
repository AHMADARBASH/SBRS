using SBRS.Application.Features.XRays.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.XRays.Mappings;

public static class XRayMappings
{
    public static XRayDto ToDto(this XRayEntity e) =>
        new(e.Id, e.ArName, e.EnName, e.Code);
}
