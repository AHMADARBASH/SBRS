using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;

namespace SBRS.Application.Features.Sessions;

/// <summary>Rules shared by the session handlers.</summary>
internal static class SessionRules
{
    public static void EnsureLogEditable(ActivityLogEntity activityLog)
    {
        if (!activityLog.IsActive)
            throw new DomainException("The activity log is inactive.");

        if (activityLog.IsCompleted)
            throw new DomainException("The activity log is completed.");
    }
}
