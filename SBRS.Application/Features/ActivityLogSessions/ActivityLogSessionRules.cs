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
}
