using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class FacilityCategoryEntity : BaseEntity
{
    private FacilityCategoryEntity() { }   // EF

    public FacilityCategoryEntity(Guid sectorId, string arName, string enName, string code)
    {
        SetSector(sectorId);
        Set(arName, enName, code);
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public string Code { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;
    public bool IsDeleted { get; private set; }
    public Guid SectorId { get; private set; }
    public SectorEntity Sector { get; private set; } = default!;

    public void Update(Guid sectorId, string arName, string enName, string code, bool isActive)
    {
        if (IsDeleted)
            throw new DomainException("The facility category is deleted and cannot be updated.");

        SetSector(sectorId);
        Set(arName, enName, code);
        IsActive = isActive;
    }

    public void Delete()
    {
        if (IsDeleted)
            throw new DomainException("The facility category is already deleted.");

        IsDeleted = true;
        IsActive = false;
    }

    private void SetSector(Guid sectorId)
    {
        if (sectorId == Guid.Empty)
            throw new DomainException("Sector is required.");

        SectorId = sectorId;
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
