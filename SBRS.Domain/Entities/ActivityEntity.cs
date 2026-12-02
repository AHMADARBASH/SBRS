using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityEntity : BaseEntity
{
    private ActivityEntity() { }   // EF

    public ActivityEntity(Guid activityCategoryId, string arName, string enName, string? details)
    {
        SetActivityCategory(activityCategoryId);
        Set(arName, enName);
        SetDetails(details);
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;
    public bool IsDeleted { get; private set; }
    public string? Details { get; private set; }
    public Guid ActivityCategoryId { get; private set; }
    public ActivityCategoryEntity ActivityCategory { get; private set; } = default!;

    public void Update(string arName, string enName, bool isActive, string? details)
    {
        if (IsDeleted)
            throw new DomainException("The activity is deleted and cannot be updated.");

        Set(arName, enName);
        IsActive = isActive;
        SetDetails(details);
    }

    public void Delete()
    {
        if (IsDeleted)
            throw new DomainException("The activity is already deleted.");

        IsDeleted = true;
        IsActive = false;
    }

    private void SetActivityCategory(Guid activityCategoryId)
    {
        if (activityCategoryId == Guid.Empty)
            throw new DomainException("Activity category is required.");

        ActivityCategoryId = activityCategoryId;
    }

    private void Set(string arName, string enName)
    {
        if (string.IsNullOrWhiteSpace(arName) || string.IsNullOrWhiteSpace(enName))
            throw new DomainException("Arabic name and English name are required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
    }

    private void SetDetails(string? details) =>
        Details = string.IsNullOrWhiteSpace(details) ? null : details.Trim();
}
