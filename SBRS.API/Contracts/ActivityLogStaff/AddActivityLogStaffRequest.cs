namespace SBRS.Contracts.ActivityLogStaff;

public sealed record AddActivityLogStaffRequest(Guid StaffId, Guid ActivityLogId);
