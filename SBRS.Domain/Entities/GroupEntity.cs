using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

/// <summary>Temporary facility-level work group. Hard deleted, never soft deleted.</summary>
public class GroupEntity : BaseEntity
{
    private GroupEntity() { }   // EF

    public GroupEntity(Guid facilityId, string arName, string enName)
    {
        if (facilityId == Guid.Empty) throw new DomainException("Facility is required.");

        FacilityId = facilityId;
        Update(arName, enName);
    }

    public Guid FacilityId { get; private set; }            // immutable
    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;

    public FacilityEntity Facility { get; private set; } = default!;

    public void Update(string arName, string enName)
    {
        if (string.IsNullOrWhiteSpace(arName)) throw new DomainException("Arabic name is required.");
        if (string.IsNullOrWhiteSpace(enName)) throw new DomainException("English name is required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
    }
}
