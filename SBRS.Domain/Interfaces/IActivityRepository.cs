using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IActivityRepository
{
    Task<ActivityEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ActivityEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<ActivityEntity> Items, int TotalCount)> GetPagedAsync(
        Guid? activityCategoryId, Guid? sectorId, bool? isActive, string? search, int page, int pageSize,
        CancellationToken ct);
    Task<IReadOnlyList<ActivityEntity>> GetByActivityCategoryIdAsync(
        Guid activityCategoryId, Guid? sectorId, bool? isActive, CancellationToken ct);
    Task<bool> ArNameExistsAsync(Guid activityCategoryId, string arName, Guid? excludeId, CancellationToken ct);
    Task<bool> EnNameExistsAsync(Guid activityCategoryId, string enName, Guid? excludeId, CancellationToken ct);
    Task<bool> ExistsForActivityCategoryAsync(Guid activityCategoryId, CancellationToken ct);
    Task<bool> HasActiveActivitiesAsync(Guid activityCategoryId, CancellationToken ct);
    Task AddAsync(ActivityEntity activity, CancellationToken ct);
}
