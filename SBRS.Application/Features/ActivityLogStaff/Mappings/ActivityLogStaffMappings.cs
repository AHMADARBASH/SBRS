using SBRS.Application.Features.ActivityLogs.Mappings;
using SBRS.Application.Features.ActivityLogStaff.DTOs;
using SBRS.Application.Features.Staff.Mappings;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ActivityLogStaff.Mappings;

public static class ActivityLogStaffMappings
{
    public static ActivityLogStaffDto ToDto(this ActivityLogStaffEntity s) =>
        new(s.Id, s.Staff.ToDto(), s.ActivityLog.ToDto(), s.CreatedAt, s.IsActive);
}
