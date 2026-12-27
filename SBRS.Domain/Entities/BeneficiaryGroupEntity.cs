using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

/// <summary>Break table between a beneficiary and a group. Hard deleted, never soft deleted.</summary>
public class BeneficiaryGroupEntity : BaseEntity
{
    private BeneficiaryGroupEntity() { }   // EF

    public BeneficiaryGroupEntity(Guid beneficiaryId, GroupEntity group)
    {
        if (beneficiaryId == Guid.Empty) throw new DomainException("Beneficiary is required.");
        if (group is null) throw new DomainException("Group is required.");

        BeneficiaryId = beneficiaryId;
        GroupId = group.Id;
        // Copied from the group (never from the client) so (BeneficiaryId, FacilityId)
        // enforces one group per facility in the database.
        FacilityId = group.FacilityId;
    }

    public Guid BeneficiaryId { get; private set; }
    public Guid GroupId { get; private set; }
    public Guid FacilityId { get; private set; }            // immutable

    public GroupEntity Group { get; private set; } = default!;
    public BeneficiaryEntity Beneficiary { get; private set; } = default!;
}
