using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class ActivityLogRepository(AppDbContext db) : IActivityLogRepository
{
    public Task<ActivityLogEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.ActivityLogs.AsNoTracking())
            .FirstOrDefaultAsync(l => l.Id == id && l.FacilityId == facilityId, ct);

    public Task<ActivityLogEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        db.ActivityLogs.FirstOrDefaultAsync(l => l.Id == id && l.FacilityId == facilityId, ct);

    public async Task<(IReadOnlyList<ActivityLogEntity> Items, int TotalCount)> GetPagedAsync(
        Guid facilityId, Guid? activityId, bool? isCompleted, bool includeInactive,
        int page, int pageSize, CancellationToken ct)
    {
        IQueryable<ActivityLogEntity> query = WithDetails(db.ActivityLogs.AsNoTracking())
            .Where(l => l.FacilityId == facilityId);

        if (activityId is { } activity)
            query = query.Where(l => l.ActivityId == activity);

        if (isCompleted is { } completed)
            query = query.Where(l => l.IsCompleted == completed);

        if (!includeInactive)
            query = query.Where(l => l.IsActive);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(l => l.StartDate)
            .ThenByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task AddAsync(ActivityLogEntity activityLog, CancellationToken ct)
    {
        db.ActivityLogs.Add(activityLog);
        return Task.CompletedTask;
    }

    // the response nests the full activity (category, facility category, sector) and the full facility
    private static IQueryable<ActivityLogEntity> WithDetails(IQueryable<ActivityLogEntity> query)
        => query.Include(l => l.Activity)
                    .ThenInclude(a => a.ActivityCategory)
                        .ThenInclude(c => c.FacilityCategory)
                            .ThenInclude(c => c.Sector)
                .Include(l => l.Activity)
                    .ThenInclude(a => a.ActivityCategory)
                        .ThenInclude(c => c.FacilityCategory)
                            .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                .ThenInclude(l => l.FacilityCapability)
                .Include(l => l.Facility)
                    .ThenInclude(f => f.Branch)
                .Include(l => l.Facility)
                    .ThenInclude(f => f.Area)
                .Include(l => l.Facility)
                    .ThenInclude(f => f.FacilityType)
                .Include(l => l.Facility)
                    .ThenInclude(f => f.FacilityCategory)
                        .ThenInclude(c => c.Sector)
                .Include(l => l.Facility)
                    .ThenInclude(f => f.FacilityCategory)
                        .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                            .ThenInclude(l => l.FacilityCapability);
}
