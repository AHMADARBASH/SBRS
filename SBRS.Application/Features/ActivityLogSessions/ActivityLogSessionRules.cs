using SBRS.Application.Features.Visits;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;

namespace SBRS.Application.Features.ActivityLogSessions;

internal static class ActivityLogSessionRules
{
    public static void EnsureLogEditable(ActivityLogEntity activityLog)
    {
        if (!activityLog.IsActive)
            throw new DomainException("The activity log is inactive.");

        if (activityLog.IsCompleted)
            throw new DomainException("The activity log is completed.");
    }

    public static void EnsureOneDayDateIsNotFuture(
        bool isOneDay, DateOnly startDate, DateOnly endDate)
    {
        EnsureOneDayDateIsNotFuture(isOneDay, startDate);
        EnsureOneDayDateIsNotFuture(isOneDay, endDate);
    }

    public static void EnsureOneDayDateIsNotFuture(bool isOneDay, DateOnly date)
    {
        if (isOneDay && date > VisitsDate.Today)
            throw new DomainException("A one-day activity log cannot have a future date.");
    }

    public static void EnsureAttendanceDateIsNotBeforeJoin(
        DateOnly sessionDate, DateTime participantCreatedAt)
    {
        if (sessionDate < VisitsDate.ToLocalDate(participantCreatedAt))
            throw new DomainException(
                "Attendance cannot be recorded for a session before the participant was added.");
    }
}
