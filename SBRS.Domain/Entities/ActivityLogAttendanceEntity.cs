using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityLogAttendanceEntity : BaseEntity
{
    private ActivityLogAttendanceEntity() { }   // EF

    public ActivityLogAttendanceEntity(Guid sessionId, Guid subscriberId, bool isAttended)
    {
        if (sessionId == Guid.Empty) throw new DomainException("Session is required.");
        if (subscriberId == Guid.Empty) throw new DomainException("Subscriber is required.");

        SessionId = sessionId;
        SubscriberId = subscriberId;
        IsAttended = isAttended;
    }

    public Guid SessionId { get; private set; }            // immutable
    public Guid SubscriberId { get; private set; }         // immutable
    public bool IsAttended { get; private set; }

    public SessionEntity Session { get; private set; } = default!;
    public SubscriberEntity Subscriber { get; private set; } = default!;

    public void SetAttendance(bool isAttended) => IsAttended = isAttended;
}
