using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class ActivityCategoryRepository(AppDbContext db) : IActivityCategoryRepository
{
    public Task<ActivityCategoryEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.ActivityCategories.AsNoTracking()
            .Include(a => a.FacilityCategory)
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, ct);

    public Task<ActivityCategoryEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct) =>
        db.ActivityCategories.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, ct);

    public async Task<(IReadOnlyList<ActivityCategoryEntity> Items, int TotalCount)> GetPagedAsync(
        Guid? facilityCategoryId, bool? isActive, bool? isOneDay, string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = db.ActivityCategories.AsNoTracking()
            .Include(a => a.FacilityCategory)
            .Where(a => !a.IsDeleted);

        if (facilityCategoryId is { } facilityCategory)
            query = query.Where(a => a.FacilityCategoryId == facilityCategory);

        if (isActive is { } active)
            query = query.Where(a => a.IsActive == active);

        if (isOneDay is { } oneDay)
            query = query.Where(a => a.IsOneDay == oneDay);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(a => a.ArName.StartsWith(term) || a.EnName.StartsWith(term));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(a => a.EnName)
            .ThenBy(a => a.ArName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<bool> ArNameExistsAsync(Guid facilityCategoryId, string arName, Guid? excludeId, CancellationToken ct) =>
        db.ActivityCategories.AnyAsync(
            a => a.FacilityCategoryId == facilityCategoryId && a.ArName == arName && !a.IsDeleted &&
                 (excludeId == null || a.Id != excludeId), ct);

    public Task<bool> EnNameExistsAsync(Guid facilityCategoryId, string enName, Guid? excludeId, CancellationToken ct) =>
        db.ActivityCategories.AnyAsync(
            a => a.FacilityCategoryId == facilityCategoryId && a.EnName == enName && !a.IsDeleted &&
                 (excludeId == null || a.Id != excludeId), ct);

    public Task<bool> ExistsForFacilityCategoryAsync(Guid facilityCategoryId, CancellationToken ct) =>
        db.ActivityCategories.AnyAsync(a => a.FacilityCategoryId == facilityCategoryId && !a.IsDeleted, ct);

    public Task AddAsync(ActivityCategoryEntity activityCategory, CancellationToken ct)
    {
        db.ActivityCategories.Add(activityCategory);
        return Task.CompletedTask;
    }
}
