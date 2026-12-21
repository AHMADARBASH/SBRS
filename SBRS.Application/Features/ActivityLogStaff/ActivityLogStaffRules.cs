using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogStaff;

// Participant rules shared by the Add Staff endpoint and AddActivityLogCommand.
// Validate and stage entities without saving; the handler calls SaveChangesAsync once.
internal static class ActivityLogStaffRules
{
    public static async Task<StaffEntity> EnsureActiveInFacilityAsync(
        Guid staffId, Guid facilityId, IStaffRepository staff, CancellationToken ct)
    {
        var staffMember = await staff.GetByIdAsync(staffId, facilityId, ct)
            ?? throw new NotFoundException(nameof(StaffEntity), staffId);

        if (!staffMember.IsActive)
            throw new DomainException("An inactive staff member cannot be assigned to an activity log.");

        return staffMember;
    }

    public static async Task EnsureNotAlreadyAssignedAsync(
        Guid staffId, Guid activityLogId,
        IActivityLogStaffRepository staffLogs, CancellationToken ct)
    {
        if (await staffLogs.ExistsAsync(staffId, activityLogId, ct))
            throw new ConflictException("A staff member is already assigned to this activity log.");
    }

    public static ActivityLogStaffEntity Stage(Guid activityLogId, Guid staffId) =>
        new(activityLogId, staffId);
}
