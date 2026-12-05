using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityLogStaffEntity : BaseEntity
{
    private ActivityLogStaffEntity() { }   // EF

    public ActivityLogStaffEntity(Guid activityLogId, Guid staffId)
    {
        if (activityLogId == Guid.Empty) throw new DomainException("Activity log is required.");
        if (staffId == Guid.Empty) throw new DomainException("Staff is required.");

        ActivityLogId = activityLogId;
        StaffId = staffId;
    }

    public Guid ActivityLogId { get; private set; }            // immutable
    public Guid StaffId { get; private set; }                  // immutable
    public bool IsActive { get; private set; } = true;

    public StaffEntity Staff { get; private set; } = default!;
    public ActivityLogEntity ActivityLog { get; private set; } = default!;

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("The activity log staff is already inactive.");

        IsActive = false;
    }
}
