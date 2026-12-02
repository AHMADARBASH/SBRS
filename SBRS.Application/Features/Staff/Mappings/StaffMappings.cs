using SBRS.Application.Features.Facilities.Mappings;
using SBRS.Application.Features.Staff.DTOs;
using SBRS.Application.Features.StaffTypes.Mappings;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Staff.Mappings;

public static class StaffMappings
{
    public static StaffDto ToDto(this StaffEntity e) =>
        new(e.Id, e.FirstName, e.LastName, e.PhoneNumber, e.BirthDate, e.IsActive,
            e.StaffType.ToDto(), e.Facility.ToDto());
}
