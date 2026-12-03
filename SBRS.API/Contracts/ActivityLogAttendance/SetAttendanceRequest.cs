namespace SBRS.Contracts.ActivityLogAttendance;

public sealed record SetAttendanceEntryRequest(Guid SubscriberId, bool IsAttended);

public sealed record SetAttendanceRequest(IReadOnlyList<SetAttendanceEntryRequest> Entries);
