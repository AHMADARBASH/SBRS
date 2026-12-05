using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class ActivityLogSessionRepository(AppDbContext db) : IActivityLogSessionRepository
{
    public Task<ActivityLogSessionEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.ActivityLogSessions.AsNoTracking())
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive && s.ActivityLog.FacilityId == facilityId, ct);

    public Task<ActivityLogSessionEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        db.ActivityLogSessions.Include(s => s.ActivityLog)
            .FirstOrDefaultAsync(s => s.Id == id && s.IsActive && s.ActivityLog.FacilityId == facilityId, ct);

    public async Task<IReadOnlyList<ActivityLogSessionEntity>> GetByActivityLogAsync(
        Guid activityLogId, Guid facilityId, CancellationToken ct) =>
        await WithDetails(db.ActivityLogSessions.AsNoTracking())
            .Where(s => s.ActivityLogId == activityLogId && s.IsActive &&
                        s.ActivityLog.FacilityId == facilityId)
            .OrderBy(s => s.Date)
            .ToListAsync(ct);

    public Task<bool> ExistsActiveOnDateAsync(
        Guid activityLogId, DateOnly date, Guid? excludeId, CancellationToken ct) =>
        db.ActivityLogSessions.AnyAsync(
            s => s.ActivityLogId == activityLogId && s.IsActive && s.Date == date &&
                 (excludeId == null || s.Id != excludeId), ct);

    public Task<int> CountActiveAsync(Guid activityLogId, CancellationToken ct) =>
        db.ActivityLogSessions.CountAsync(s => s.ActivityLogId == activityLogId && s.IsActive, ct);

    public async Task<IReadOnlyList<ActivityLogSessionEntity>> GetActiveByActivityLogAsync(
        Guid activityLogId, CancellationToken ct) =>
        await db.ActivityLogSessions
            .Where(s => s.ActivityLogId == activityLogId && s.IsActive)
            .ToListAsync(ct);

    public async Task<DateOnly?> GetLatestActiveDateAsync(
        Guid activityLogId, Guid? excludeId, CancellationToken ct) =>
        await db.ActivityLogSessions
            .Where(s => s.ActivityLogId == activityLogId && s.IsActive &&
                        (excludeId == null || s.Id != excludeId))
            .OrderByDescending(s => s.Date)
            .Select(s => (DateOnly?)s.Date)
            .FirstOrDefaultAsync(ct);

    public Task<bool> HasActiveActivityLogSessionsOutsideRangeAsync(
        Guid activityLogId, DateOnly startDate, DateOnly endDate, CancellationToken ct) =>
        db.ActivityLogSessions.AnyAsync(
            s => s.ActivityLogId == activityLogId && s.IsActive &&
                 (s.Date < startDate || s.Date > endDate), ct);

    public Task AddAsync(ActivityLogSessionEntity activityLogSession, CancellationToken ct)
    {
        db.ActivityLogSessions.Add(activityLogSession);
        return Task.CompletedTask;
    }

    public Task AddRangeAsync(
        IReadOnlyList<ActivityLogSessionEntity> activityLogSessions, CancellationToken ct)
    {
        db.ActivityLogSessions.AddRange(activityLogSessions);
        return Task.CompletedTask;
    }

    // the response nests the full activity log (activity, category, sector, facility)
    private static IQueryable<ActivityLogSessionEntity> WithDetails(
        IQueryable<ActivityLogSessionEntity> query)
        => query.Include(s => s.ActivityLog)
                    .ThenInclude(l => l.Activity)
                        .ThenInclude(a => a.ActivityCategory)
                            .ThenInclude(c => c.FacilityCategory)
                                .ThenInclude(c => c.Sector)
                .Include(s => s.ActivityLog)
                    .ThenInclude(l => l.Activity)
                        .ThenInclude(a => a.ActivityCategory)
                            .ThenInclude(c => c.FacilityCategory)
                                .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                    .ThenInclude(l => l.FacilityCapability)
                .Include(s => s.ActivityLog)
                    .ThenInclude(l => l.Facility)
                        .ThenInclude(f => f.Branch)
                .Include(s => s.ActivityLog)
                    .ThenInclude(l => l.Facility)
                        .ThenInclude(f => f.Area)
                .Include(s => s.ActivityLog)
                    .ThenInclude(l => l.Facility)
                        .ThenInclude(f => f.FacilityType)
                .Include(s => s.ActivityLog)
                    .ThenInclude(l => l.Facility)
                        .ThenInclude(f => f.FacilityCategory)
                            .ThenInclude(c => c.Sector)
                .Include(s => s.ActivityLog)
                    .ThenInclude(l => l.Facility)
                        .ThenInclude(f => f.FacilityCategory)
                            .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                .ThenInclude(l => l.FacilityCapability);
}
