using SBRS.Application.Features.StaffTypes.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.StaffTypes.Mappings;

public static class StaffTypeMappings
{
    public static StaffTypeDto ToDto(this StaffTypeEntity t) =>
        new(t.Id, t.ArName, t.EnName, t.IsActive);
}
