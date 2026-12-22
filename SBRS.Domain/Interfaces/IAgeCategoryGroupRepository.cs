using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IAgeCategoryGroupRepository
{
    Task<AgeCategoryGroupEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<AgeCategoryGroupEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<AgeCategoryGroupEntity>> GetAllAsync(bool includeInactive, CancellationToken ct);
    Task<bool> ArNameExistsAsync(string arName, Guid? excludeId, CancellationToken ct);
    Task<bool> EnNameExistsAsync(string enName, Guid? excludeId, CancellationToken ct);
    Task AddAsync(AgeCategoryGroupEntity group, CancellationToken ct);
}
