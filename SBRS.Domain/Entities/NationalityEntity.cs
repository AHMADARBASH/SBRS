using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class NationalityEntity : BaseEntity
{
    private NationalityEntity() { }   // EF

    public NationalityEntity(string arName, string enName, int displayIndex = 0)
    {
        Set(arName, enName);
        DisplayIndex = displayIndex;
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public int DisplayIndex { get; private set; }

    public void Update(string arName, string enName) => Set(arName, enName);

    public void SetDisplayIndex(int displayIndex)
    {
        if (displayIndex < 0)
            throw new DomainException("The display index cannot be negative.");

        DisplayIndex = displayIndex;
    }

    private void Set(string arName, string enName)
    {
        if (string.IsNullOrWhiteSpace(arName) || string.IsNullOrWhiteSpace(enName))
            throw new DomainException("Arabic name and English name are required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
    }
}
