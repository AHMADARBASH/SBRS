using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class SectorEntity : BaseEntity
{
    private SectorEntity() { }   // EF

    public SectorEntity(Guid facilityCategoryId, string arName, string enName, string code)
    {
        SetFacilityCategory(facilityCategoryId);
        Set(arName, enName, code);
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public string Code { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;
    public bool IsDeleted { get; private set; }
    public Guid FacilityCategoryId { get; private set; }
    public FacilityCategoryEntity FacilityCategory { get; private set; } = default!;

    public void Update(Guid facilityCategoryId, string arName, string enName, string code, bool isActive)
    {
        if (IsDeleted)
            throw new DomainException("The sector is deleted and cannot be updated.");

        SetFacilityCategory(facilityCategoryId);
        Set(arName, enName, code);
        IsActive = isActive;
    }

    public void Delete()
    {
        if (IsDeleted)
            throw new DomainException("The sector is already deleted.");

        IsDeleted = true;
        IsActive = false;
    }

    private void SetFacilityCategory(Guid facilityCategoryId)
    {
        if (facilityCategoryId == Guid.Empty)
            throw new DomainException("Facility category is required.");

        FacilityCategoryId = facilityCategoryId;
    }

    private void Set(string arName, string enName, string code)
    {
        if (string.IsNullOrWhiteSpace(arName) || string.IsNullOrWhiteSpace(enName) || string.IsNullOrWhiteSpace(code))
            throw new DomainException("Arabic name, English name and code are required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
        Code = code.Trim();
    }
}
