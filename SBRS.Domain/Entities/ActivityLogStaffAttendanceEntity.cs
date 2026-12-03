using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityLogStaffAttendanceEntity : BaseEntity
{
    private ActivityLogStaffAttendanceEntity() { }   // EF

    public ActivityLogStaffAttendanceEntity(
        Guid activityLogSessionId, Guid activityLogStaffId, bool isAttended)
    {
        if (activityLogSessionId == Guid.Empty)
            throw new DomainException("Activity log session is required.");
        if (activityLogStaffId == Guid.Empty)
            throw new DomainException("Activity log staff is required.");

        ActivityLogSessionId = activityLogSessionId;
        ActivityLogStaffId = activityLogStaffId;
        IsAttended = isAttended;
    }

    public Guid ActivityLogSessionId { get; private set; }     // immutable
    public Guid ActivityLogStaffId { get; private set; }       // immutable
    public bool IsAttended { get; private set; }

    public ActivityLogSessionEntity ActivityLogSession { get; private set; } = default!;
    public ActivityLogStaffEntity ActivityLogStaff { get; private set; } = default!;

    public void SetAttendance(bool isAttended) => IsAttended = isAttended;
}
