namespace SBRS.Contracts.ActivityLogStaffAttendance;

public sealed record SetActivityLogStaffAttendanceEntryRequest(
    Guid ActivityLogStaffId, bool IsAttended);

public sealed record SetActivityLogStaffAttendanceRequest(
    IReadOnlyList<SetActivityLogStaffAttendanceEntryRequest> Entries);
