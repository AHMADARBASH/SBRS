using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class MedicalServiceEntity : BaseEntity
{
    private MedicalServiceEntity() { }   // EF

    public MedicalServiceEntity(string arName, string enName, string code, Guid categoryId)
    {
        Set(arName, enName, code, categoryId);
        IsActive = true;
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public string Code { get; private set; } = default!;
    public Guid CategoryId { get; private set; }
    public bool IsActive { get; private set; } = true;

    public MedicalServiceCategoryEntity Category { get; private set; } = default!;

    public void Update(string arName, string enName, string code, Guid categoryId) =>
        Set(arName, enName, code, categoryId);

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("The medical service is already deactivated.");

        IsActive = false;
    }

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("The medical service is already active.");

        IsActive = true;
    }

    private void Set(string arName, string enName, string code, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(arName) || string.IsNullOrWhiteSpace(enName) || string.IsNullOrWhiteSpace(code))
            throw new DomainException("Arabic name, English name and code are required.");
        if (categoryId == Guid.Empty)
            throw new DomainException("Medical service category is required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
        Code = code.Trim();
        CategoryId = categoryId;
    }
}
