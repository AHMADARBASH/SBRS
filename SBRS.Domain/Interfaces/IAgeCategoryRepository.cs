using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IAgeCategoryRepository
{
    Task<AgeCategoryEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<AgeCategoryEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<AgeCategoryEntity>> GetAllAsync(CancellationToken ct);
    Task<IReadOnlyList<AgeCategoryEntity>> GetByGroupIdAsync(Guid ageCategoryGroupId, CancellationToken ct);
    Task<bool> ArNameExistsAsync(Guid ageCategoryGroupId, string arName, Guid? excludeId, CancellationToken ct);
    Task<bool> EnNameExistsAsync(Guid ageCategoryGroupId, string enName, Guid? excludeId, CancellationToken ct);
    Task<bool> HasOverlappingRangeAsync(Guid ageCategoryGroupId, int from, int to,
        Guid? excludeId, CancellationToken ct);
    Task AddAsync(AgeCategoryEntity category, CancellationToken ct);
    Task DeleteAsync(AgeCategoryEntity category, CancellationToken ct);
}
