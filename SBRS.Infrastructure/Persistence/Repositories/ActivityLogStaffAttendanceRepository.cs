using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class ActivityLogStaffAttendanceRepository(AppDbContext db)
    : IActivityLogStaffAttendanceRepository
{
    public Task<ActivityLogStaffAttendanceEntity?> GetByIdAsync(
        Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.ActivityLogStaffAttendances.AsNoTracking())
            .FirstOrDefaultAsync(a => a.Id == id &&
                                      a.ActivityLogSession.IsActive &&
                                      a.ActivityLogSession.ActivityLog.FacilityId == facilityId, ct);

    public async Task<IReadOnlyList<ActivityLogStaffAttendanceEntity>>
        GetByActivityLogSessionAsync(
            Guid activityLogSessionId, Guid facilityId, CancellationToken ct) =>
        await WithDetails(db.ActivityLogStaffAttendances.AsNoTracking())
            .Where(a => a.ActivityLogSessionId == activityLogSessionId &&
                        a.ActivityLogSession.ActivityLog.FacilityId == facilityId)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ActivityLogStaffAttendanceEntity>> GetForUpdateAsync(
        Guid activityLogSessionId, IReadOnlyCollection<Guid> activityLogStaffIds,
        CancellationToken ct) =>
        await db.ActivityLogStaffAttendances
            .Where(a => a.ActivityLogSessionId == activityLogSessionId &&
                        activityLogStaffIds.Contains(a.ActivityLogStaffId))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ActivityLogStaffAttendanceEntity>>
        GetByActivityLogSessionAndActivityLogStaffIdsAsync(
            Guid activityLogSessionId, IReadOnlyCollection<Guid> activityLogStaffIds,
            CancellationToken ct) =>
        await WithDetails(db.ActivityLogStaffAttendances.AsNoTracking())
            .Where(a => a.ActivityLogSessionId == activityLogSessionId &&
                        activityLogStaffIds.Contains(a.ActivityLogStaffId))
            .OrderBy(a => a.CreatedAt)
            .ToListAsync(ct);

    public Task AddRangeAsync(
        IReadOnlyList<ActivityLogStaffAttendanceEntity> rows, CancellationToken ct)
    {
        db.ActivityLogStaffAttendances.AddRange(rows);
        return Task.CompletedTask;
    }

    public async Task RemoveByActivityLogStaffIdAsync(
        Guid activityLogStaffId, CancellationToken ct)
    {
        var rows = await db.ActivityLogStaffAttendances
            .Where(a => a.ActivityLogStaffId == activityLogStaffId)
            .ToListAsync(ct);

        db.ActivityLogStaffAttendances.RemoveRange(rows);
    }

    // the response nests the full session and the full activity log staff (each with its own activity log)
    private static IQueryable<ActivityLogStaffAttendanceEntity> WithDetails(
        IQueryable<ActivityLogStaffAttendanceEntity> query)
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
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.Staff)
                        .ThenInclude(s => s.StaffType)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.Staff)
                        .ThenInclude(s => s.Facility)
                            .ThenInclude(f => f.Branch)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.Staff)
                        .ThenInclude(s => s.Facility)
                            .ThenInclude(f => f.Area)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.Staff)
                        .ThenInclude(s => s.Facility)
                            .ThenInclude(f => f.FacilityType)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.Staff)
                        .ThenInclude(s => s.Facility)
                            .ThenInclude(f => f.FacilityCategory)
                                .ThenInclude(c => c.Sector)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.Staff)
                        .ThenInclude(s => s.Facility)
                            .ThenInclude(f => f.FacilityCategory)
                                .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                    .ThenInclude(l => l.FacilityCapability)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Activity)
                            .ThenInclude(x => x.ActivityCategory)
                                .ThenInclude(c => c.FacilityCategory)
                                    .ThenInclude(c => c.Sector)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Activity)
                            .ThenInclude(x => x.ActivityCategory)
                                .ThenInclude(c => c.FacilityCategory)
                                    .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                        .ThenInclude(l => l.FacilityCapability)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.Branch)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.Area)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.FacilityType)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.FacilityCategory)
                                .ThenInclude(c => c.Sector)
                .Include(a => a.ActivityLogStaff)
                    .ThenInclude(s => s.ActivityLog)
                        .ThenInclude(l => l.Facility)
                            .ThenInclude(f => f.FacilityCategory)
                                .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                    .ThenInclude(l => l.FacilityCapability);
}
