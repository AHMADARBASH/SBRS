using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityCategoryEntity : BaseEntity
{
    private ActivityCategoryEntity() { }   // EF

    public ActivityCategoryEntity(Guid sectorId, string arName, string enName, bool isOneDay)
    {
        SetSector(sectorId);
        Set(arName, enName);
        IsOneDay = isOneDay;
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;
    public bool IsDeleted { get; private set; }
    public bool IsOneDay { get; private set; }
    public Guid SectorId { get; private set; }
    public SectorEntity Sector { get; private set; } = default!;

    public void Update(Guid sectorId, string arName, string enName, bool isOneDay, bool isActive)
    {
        if (IsDeleted)
            throw new DomainException("The activity category is deleted and cannot be updated.");

        SetSector(sectorId);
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

    private void SetSector(Guid sectorId)
    {
        if (sectorId == Guid.Empty)
            throw new DomainException("Sector is required.");

        SectorId = sectorId;
    }

    private void Set(string arName, string enName)
    {
        if (string.IsNullOrWhiteSpace(arName) || string.IsNullOrWhiteSpace(enName))
            throw new DomainException("Arabic name and English name are required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
    }
}
