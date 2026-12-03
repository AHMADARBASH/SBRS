using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityLogAttendanceEntity : BaseEntity
{
    private ActivityLogAttendanceEntity() { }   // EF

    public ActivityLogAttendanceEntity(Guid activityLogSessionId, Guid subscriberId, bool isAttended)
    {
        if (activityLogSessionId == Guid.Empty)
            throw new DomainException("Activity log session is required.");
        if (subscriberId == Guid.Empty) throw new DomainException("Subscriber is required.");

        ActivityLogSessionId = activityLogSessionId;
        SubscriberId = subscriberId;
        IsAttended = isAttended;
    }

    public Guid ActivityLogSessionId { get; private set; }   // immutable
    public Guid SubscriberId { get; private set; }           // immutable
    public bool IsAttended { get; private set; }

    public ActivityLogSessionEntity ActivityLogSession { get; private set; } = default!;
    public SubscriberEntity Subscriber { get; private set; } = default!;

    public void SetAttendance(bool isAttended) => IsAttended = isAttended;
}
