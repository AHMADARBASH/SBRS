using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class AgeCategoryEntity : BaseEntity
{
    private AgeCategoryEntity() { }   // EF

    public AgeCategoryEntity(Guid ageCategoryGroupId, string arName, string enName, int from, int to)
    {
        if (ageCategoryGroupId == Guid.Empty)
            throw new DomainException("Age category group is required.");

        AgeCategoryGroupId = ageCategoryGroupId;
        SetNames(arName, enName);
        SetRange(from, to);
    }

    public string ArName { get; private set; } = default!;
    public string EnName { get; private set; } = default!;
    public int From { get; private set; }
    public int To { get; private set; }
    public Guid AgeCategoryGroupId { get; private set; }          // immutable
    public AgeCategoryGroupEntity AgeCategoryGroup { get; private set; } = default!;

    public void Update(string arName, string enName, int from, int to)
    {
        SetNames(arName, enName);
        SetRange(from, to);
    }

    private void SetNames(string arName, string enName)
    {
        if (string.IsNullOrWhiteSpace(arName) || string.IsNullOrWhiteSpace(enName))
            throw new DomainException("Arabic name and English name are required.");

        ArName = arName.Trim();
        EnName = enName.Trim();
    }

    private void SetRange(int from, int to)
    {
        if (from < 0)
            throw new DomainException("From must be greater than or equal to zero.");
        if (to < from)
            throw new DomainException("To must be greater than or equal to From.");

        From = from;
        To = to;
    }
}
