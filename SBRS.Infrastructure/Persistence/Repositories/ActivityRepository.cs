using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class ActivityRepository(AppDbContext db) : IActivityRepository
{
    public Task<ActivityEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Activities.AsNoTracking()
            .Include(a => a.ActivityCategory)
                .ThenInclude(c => c.FacilityCategory)
                    .ThenInclude(c => c.Sector)
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, ct);

    public Task<ActivityEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct) =>
        db.Activities.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted, ct);

    public async Task<(IReadOnlyList<ActivityEntity> Items, int TotalCount)> GetPagedAsync(
        Guid? activityCategoryId, Guid? sectorId, bool? isActive, string? search, int page, int pageSize,
        CancellationToken ct)
    {
        var query = db.Activities.AsNoTracking()
            .Include(a => a.ActivityCategory)
                .ThenInclude(c => c.FacilityCategory)
                    .ThenInclude(c => c.Sector)
            .Where(a => !a.IsDeleted);

        if (activityCategoryId is { } activityCategory)
            query = query.Where(a => a.ActivityCategoryId == activityCategory);

        if (sectorId is { } sector)
            query = query.Where(a => a.ActivityCategory.FacilityCategory.SectorId == sector);

        if (isActive is { } active)
            query = query.Where(a => a.IsActive == active);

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

    public async Task<IReadOnlyList<ActivityEntity>> GetByActivityCategoryIdAsync(
        Guid activityCategoryId, Guid? sectorId, bool? isActive, CancellationToken ct)
    {
        var query = db.Activities.AsNoTracking()
            .Include(a => a.ActivityCategory)
                .ThenInclude(c => c.FacilityCategory)
                    .ThenInclude(c => c.Sector)
            .Where(a => !a.IsDeleted && a.ActivityCategoryId == activityCategoryId);

        if (sectorId is { } sector)
            query = query.Where(a => a.ActivityCategory.FacilityCategory.SectorId == sector);

        if (isActive is { } active)
            query = query.Where(a => a.IsActive == active);

        return await query
            .OrderBy(a => a.ArName)
            .ThenBy(a => a.EnName)
            .ToListAsync(ct);
    }

    public Task<bool> ArNameExistsAsync(Guid activityCategoryId, string arName, Guid? excludeId, CancellationToken ct) =>
        db.Activities.AnyAsync(
            a => a.ActivityCategoryId == activityCategoryId && a.ArName == arName && !a.IsDeleted &&
                 (excludeId == null || a.Id != excludeId), ct);

    public Task<bool> EnNameExistsAsync(Guid activityCategoryId, string enName, Guid? excludeId, CancellationToken ct) =>
        db.Activities.AnyAsync(
            a => a.ActivityCategoryId == activityCategoryId && a.EnName == enName && !a.IsDeleted &&
                 (excludeId == null || a.Id != excludeId), ct);

    public Task<bool> ExistsForActivityCategoryAsync(Guid activityCategoryId, CancellationToken ct) =>
        db.Activities.AnyAsync(a => a.ActivityCategoryId == activityCategoryId && !a.IsDeleted, ct);

    public Task<bool> HasActiveActivitiesAsync(Guid activityCategoryId, CancellationToken ct) =>
        db.Activities.AnyAsync(
            a => a.ActivityCategoryId == activityCategoryId && a.IsActive && !a.IsDeleted, ct);

    public Task AddAsync(ActivityEntity activity, CancellationToken ct)
    {
        db.Activities.Add(activity);
        return Task.CompletedTask;
    }
}
