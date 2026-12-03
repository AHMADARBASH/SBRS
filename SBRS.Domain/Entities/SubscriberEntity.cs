using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class SubscriberEntity : BaseEntity
{
    private SubscriberEntity() { }   // EF

    public SubscriberEntity(Guid beneficiaryId, Guid activityLogId)
    {
        if (beneficiaryId == Guid.Empty) throw new DomainException("Beneficiary is required.");
        if (activityLogId == Guid.Empty) throw new DomainException("Activity log is required.");

        BeneficiaryId = beneficiaryId;
        ActivityLogId = activityLogId;
    }

    public Guid BeneficiaryId { get; private set; }            // immutable
    public Guid ActivityLogId { get; private set; }            // immutable

    public BeneficiaryEntity Beneficiary { get; private set; } = default!;
    public ActivityLogEntity ActivityLog { get; private set; } = default!;
}
