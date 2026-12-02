using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class StaffTypeEntity : BaseEntity
{
    private StaffTypeEntity() { }   // EF

    public StaffTypeEntity(string arName, string enName)
    {
        Set(arName, enName);
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;

    public void Update(string arName, string enName, bool isActive)
    {
        Set(arName, enName);
        IsActive = isActive;
    }

    public void Delete()
    {
        if (!IsActive)
            throw new DomainException("The staff type is already deleted.");

        IsActive = false;
    }

    private void Set(string arName, string enName)
    {
        if (string.IsNullOrWhiteSpace(arName) || string.IsNullOrWhiteSpace(enName))
            throw new DomainException("Arabic name and English name are required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
    }
}
