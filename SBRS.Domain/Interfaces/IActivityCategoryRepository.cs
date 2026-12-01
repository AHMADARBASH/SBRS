using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IActivityCategoryRepository
{
    Task<ActivityCategoryEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ActivityCategoryEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<ActivityCategoryEntity> Items, int TotalCount)> GetPagedAsync(
        Guid? facilityCategoryId, bool? isActive, bool? isOneDay, string? search, int page, int pageSize, CancellationToken ct);
    Task<bool> ArNameExistsAsync(Guid facilityCategoryId, string arName, Guid? excludeId, CancellationToken ct);
    Task<bool> EnNameExistsAsync(Guid facilityCategoryId, string enName, Guid? excludeId, CancellationToken ct);
    Task<bool> ExistsForFacilityCategoryAsync(Guid facilityCategoryId, CancellationToken ct);
    Task AddAsync(ActivityCategoryEntity activityCategory, CancellationToken ct);
}
