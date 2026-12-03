using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class ActivityLogAttendanceRepository(AppDbContext db) : IActivityLogAttendanceRepository
{
    public Task<ActivityLogAttendanceEntity?> GetByIdAsync(
        Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.ActivityLogAttendances.AsNoTracking())
            .FirstOrDefaultAsync(a => a.Id == id &&
                                      a.ActivityLogSession.IsActive &&
                                      a.ActivityLogSession.ActivityLog.FacilityId == facilityId, ct);

    public async Task<IReadOnlyList<ActivityLogAttendanceEntity>> GetByActivityLogSessionAsync(
        Guid activityLogSessionId, Guid facilityId, CancellationToken ct) =>
        await WithDetails(db.ActivityLogAttendances.AsNoTracking())
            .Where(a => a.ActivityLogSessionId == activityLogSessionId &&
                        a.ActivityLogSession.ActivityLog.FacilityId == facilityId)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ActivityLogAttendanceEntity>> GetForUpdateAsync(
        Guid activityLogSessionId, IReadOnlyCollection<Guid> activityLogSubscriberIds,
        CancellationToken ct) =>
        await db.ActivityLogAttendances
            .Where(a => a.ActivityLogSessionId == activityLogSessionId &&
                        activityLogSubscriberIds.Contains(a.ActivityLogSubscriberId))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ActivityLogAttendanceEntity>>
        GetByActivityLogSessionAndActivityLogSubscriberIdsAsync(
            Guid activityLogSessionId, IReadOnlyCollection<Guid> activityLogSubscriberIds,
            CancellationToken ct) =>
        await WithDetails(db.ActivityLogAttendances.AsNoTracking())
            .Where(a => a.ActivityLogSessionId == activityLogSessionId &&
                        activityLogSubscriberIds.Contains(a.ActivityLogSubscriberId))
            .OrderBy(a => a.CreatedAt)
            .ToListAsync(ct);

    public Task AddRangeAsync(
        IReadOnlyList<ActivityLogAttendanceEntity> rows, CancellationToken ct)
    {
        db.ActivityLogAttendances.AddRange(rows);
        return Task.CompletedTask;
    }

    public async Task RemoveByActivityLogSubscriberIdAsync(
        Guid activityLogSubscriberId, CancellationToken ct)
    {
        var rows = await db.ActivityLogAttendances
            .Where(a => a.ActivityLogSubscriberId == activityLogSubscriberId)
            .ToListAsync(ct);

        db.ActivityLogAttendances.RemoveRange(rows);
    }

    // the response nests the full session and the full subscriber (each with its own activity log)
    private static IQueryable<ActivityLogAttendanceEntity> WithDetails(
        IQueryable<ActivityLogAttendanceEntity> query)
        => query.Include(a => a.ActivityLogSession)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Activity)
                            .ThenInclude(x => x.ActivityCategory)
                                .ThenInclude(c => c.FacilityCategory)
                                    .ThenInclude(c => c.Sector)
                .Include(a => a.ActivityLogSession)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Activity)
                            .ThenInclude(x => x.ActivityCategory)
                                .ThenInclude(c => c.FacilityCategory)
                                    .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                        .ThenInclude(l => l.FacilityCapability)
                .Include(a => a.ActivityLogSession)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.Branch)
                .Include(a => a.ActivityLogSession)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.Area)
                .Include(a => a.ActivityLogSession)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.FacilityType)
                .Include(a => a.ActivityLogSession)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.FacilityCategory)
                                .ThenInclude(c => c.Sector)
                .Include(a => a.ActivityLogSession)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.FacilityCategory)
                                .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                    .ThenInclude(l => l.FacilityCapability)
                .Include(a => a.ActivityLogSubscriber)
                    .ThenInclude(s => s.Beneficiary)
                .Include(a => a.ActivityLogSubscriber)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Activity)
                            .ThenInclude(x => x.ActivityCategory)
                                .ThenInclude(c => c.FacilityCategory)
                                    .ThenInclude(c => c.Sector)
                .Include(a => a.ActivityLogSubscriber)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Activity)
                            .ThenInclude(x => x.ActivityCategory)
                                .ThenInclude(c => c.FacilityCategory)
                                    .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                        .ThenInclude(l => l.FacilityCapability)
                .Include(a => a.ActivityLogSubscriber)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.Branch)
                .Include(a => a.ActivityLogSubscriber)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.Area)
                .Include(a => a.ActivityLogSubscriber)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.FacilityType)
                .Include(a => a.ActivityLogSubscriber)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.FacilityCategory)
                                .ThenInclude(c => c.Sector)
                .Include(a => a.ActivityLogSubscriber)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.FacilityCategory)
                                .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                    .ThenInclude(l => l.FacilityCapability);
}
