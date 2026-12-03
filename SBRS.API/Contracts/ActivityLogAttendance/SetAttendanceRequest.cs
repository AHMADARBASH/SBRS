namespace SBRS.Contracts.ActivityLogAttendance;

public sealed record SetAttendanceEntryRequest(Guid ActivityLogSubscriberId, bool IsAttended);

public sealed record SetAttendanceRequest(IReadOnlyList<SetAttendanceEntryRequest> Entries);
