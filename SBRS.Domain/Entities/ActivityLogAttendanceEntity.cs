using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityLogAttendanceEntity : BaseEntity
{
    private ActivityLogAttendanceEntity() { }   // EF

    public ActivityLogAttendanceEntity(
        Guid activityLogSessionId, Guid activityLogSubscriberId, bool isAttended)
    {
        if (activityLogSessionId == Guid.Empty)
            throw new DomainException("Activity log session is required.");
        if (activityLogSubscriberId == Guid.Empty)
            throw new DomainException("Activity log subscriber is required.");

        ActivityLogSessionId = activityLogSessionId;
        ActivityLogSubscriberId = activityLogSubscriberId;
        IsAttended = isAttended;
    }

    public Guid ActivityLogSessionId { get; private set; }        // immutable
    public Guid ActivityLogSubscriberId { get; private set; }     // immutable
    public bool IsAttended { get; private set; }

    public ActivityLogSessionEntity ActivityLogSession { get; private set; } = default!;
    public ActivityLogSubscriberEntity ActivityLogSubscriber { get; private set; } = default!;

    public void SetAttendance(bool isAttended) => IsAttended = isAttended;
}
