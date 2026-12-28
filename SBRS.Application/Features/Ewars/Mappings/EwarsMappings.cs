using SBRS.Application.Features.Ewars.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Ewars.Mappings;

public static class EwarsMappings
{
    public static EwarsDto ToDto(this EwarsEntity e) =>
        new(e.Id, e.ArName, e.EnName, e.Code);
}
