using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityLogSubscriberEntity : BaseEntity
{
    private ActivityLogSubscriberEntity() { }   // EF

    public ActivityLogSubscriberEntity(Guid beneficiaryId, Guid activityLogId)
    {
        if (beneficiaryId == Guid.Empty) throw new DomainException("Beneficiary is required.");
        if (activityLogId == Guid.Empty) throw new DomainException("Activity log is required.");

        BeneficiaryId = beneficiaryId;
        ActivityLogId = activityLogId;
    }

    public Guid BeneficiaryId { get; private set; }            // immutable
    public Guid ActivityLogId { get; private set; }            // immutable
    public bool IsActive { get; private set; } = true;

    public BeneficiaryEntity Beneficiary { get; private set; } = default!;
    public ActivityLogEntity ActivityLog { get; private set; } = default!;

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("The activity log subscriber is already inactive.");

        IsActive = false;
    }
}
