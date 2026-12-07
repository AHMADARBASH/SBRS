using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.Staff.DTOs;

namespace SBRS.Application.Features.ActivityLogStaff.DTOs;

public sealed record ActivityLogStaffDto(
    Guid Id,
    StaffDto Staff,
    ActivityLogDto ActivityLog,
    DateTime CreatedAt,
    bool IsActive);
