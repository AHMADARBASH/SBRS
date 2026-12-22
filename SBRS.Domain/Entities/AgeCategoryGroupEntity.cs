using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class AgeCategoryGroupEntity : BaseEntity
{
    private AgeCategoryGroupEntity() { }   // EF

    public AgeCategoryGroupEntity(string arName, string enName)
    {
        SetNames(arName, enName);
        IsActive = true;
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;

    public ICollection<AgeCategoryEntity> AgeCategories { get; private set; } = new List<AgeCategoryEntity>();

    public void Update(string arName, string enName) => SetNames(arName, enName);

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("The age category group is already deactivated.");

        IsActive = false;
    }

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("The age category group is already active.");

        IsActive = true;
    }

    private void SetNames(string arName, string enName)
    {
        if (string.IsNullOrWhiteSpace(arName) || string.IsNullOrWhiteSpace(enName))
            throw new DomainException("Arabic name and English name are required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
    }
}
