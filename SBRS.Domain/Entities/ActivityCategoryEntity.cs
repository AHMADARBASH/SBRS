using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityCategoryEntity : BaseEntity
{
    private ActivityCategoryEntity() { }   // EF

    public ActivityCategoryEntity(Guid facilityCategoryId, string arName, string enName, bool isOneDay)
    {
        SetFacilityCategory(facilityCategoryId);
        Set(arName, enName);
        IsOneDay = isOneDay;
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;
    public bool IsDeleted { get; private set; }
    public bool IsOneDay { get; private set; }
    public Guid FacilityCategoryId { get; private set; }
    public FacilityCategoryEntity FacilityCategory { get; private set; } = default!;

    public void Update(Guid facilityCategoryId, string arName, string enName, bool isOneDay, bool isActive)
    {
        if (IsDeleted)
            throw new DomainException("The activity category is deleted and cannot be updated.");

        SetFacilityCategory(facilityCategoryId);
        Set(arName, enName);
        IsOneDay = isOneDay;
        IsActive = isActive;
    }

    public void Delete()
    {
        if (IsDeleted)
            throw new DomainException("The activity category is already deleted.");

        IsDeleted = true;
        IsActive = false;
    }

    private void SetFacilityCategory(Guid facilityCategoryId)
    {
        if (facilityCategoryId == Guid.Empty)
            throw new DomainException("Facility category is required.");

        FacilityCategoryId = facilityCategoryId;
    }

    private void Set(string arName, string enName)
    {
        if (string.IsNullOrWhiteSpace(arName) || string.IsNullOrWhiteSpace(enName))
            throw new DomainException("Arabic name and English name are required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
    }
}
