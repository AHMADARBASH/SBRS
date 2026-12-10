namespace SBRS.Contracts.ActivityLogStaff;

public sealed record AddActivityLogStaffRequest(
    IReadOnlyList<Guid> StaffIds, Guid ActivityLogId);
