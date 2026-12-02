using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

/// <summary>
/// Links a capability to a facility category. The row is never removed: removing a capability
/// from a category only deactivates the link, so re-adding it reactivates the same row.
/// </summary>
public class FacilityCategoryCapabilityEntity : BaseEntity
{
    private FacilityCategoryCapabilityEntity() { }   // EF

    public FacilityCategoryCapabilityEntity(Guid facilityCategoryId, Guid facilityCapabilityId)
    {
        if (facilityCategoryId == Guid.Empty) throw new DomainException("Facility category is required.");
        if (facilityCapabilityId == Guid.Empty) throw new DomainException("Facility capability is required.");

        FacilityCategoryId = facilityCategoryId;
        FacilityCapabilityId = facilityCapabilityId;
    }

    public Guid FacilityCategoryId { get; private set; }
    public Guid FacilityCapabilityId { get; private set; }
    public bool IsActive { get; private set; } = true;
    public FacilityCapabilityEntity FacilityCapability { get; private set; } = default!;

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("The capability is already assigned to this facility category.");

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("The capability is already removed from this facility category.");

        IsActive = false;
    }
}
