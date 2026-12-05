using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class ActivityLogStaffRepository(AppDbContext db) : IActivityLogStaffRepository
{
    public Task<ActivityLogStaffEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.ActivityLogStaff.AsNoTracking())
            .FirstOrDefaultAsync(
                s => s.Id == id && s.ActivityLog.FacilityId == facilityId && s.IsActive, ct);

    public Task<ActivityLogStaffEntity?> GetByIdTrackedAsync(
        Guid id, Guid facilityId, CancellationToken ct) =>
        db.ActivityLogStaff.Include(s => s.ActivityLog)
            .ThenInclude(l => l.Activity)
                .ThenInclude(a => a.ActivityCategory)
            .FirstOrDefaultAsync(s => s.Id == id && s.ActivityLog.FacilityId == facilityId, ct);

    public async Task<IReadOnlyList<ActivityLogStaffEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct) =>
        await WithDetails(db.ActivityLogStaff.AsNoTracking())
            .Where(s => ids.Contains(s.Id))
            .ToListAsync(ct);

    public async Task<(IReadOnlyList<ActivityLogStaffEntity> Items, int TotalCount)>
        GetPagedByActivityLogAsync(
            Guid activityLogId, Guid facilityId, int page, int pageSize,
            bool includeInactive = false, CancellationToken ct = default)
    {
        var query = WithDetails(db.ActivityLogStaff.AsNoTracking())
            .Where(s => s.ActivityLogId == activityLogId && s.ActivityLog.FacilityId == facilityId)
            .Where(s => includeInactive || s.IsActive);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<bool> ExistsAsync(Guid staffId, Guid activityLogId, CancellationToken ct) =>
        db.ActivityLogStaff.AnyAsync(
            s => s.StaffId == staffId && s.ActivityLogId == activityLogId && s.IsActive, ct);

    public Task AddAsync(ActivityLogStaffEntity activityLogStaff, CancellationToken ct)
    {
        db.ActivityLogStaff.Add(activityLogStaff);
        return Task.CompletedTask;
    }

    // the response nests the full staff (staff type and facility) and the full activity log
    private static IQueryable<ActivityLogStaffEntity> WithDetails(
        IQueryable<ActivityLogStaffEntity> query)
        => query.Include(s => s.Staff)
                    .ThenInclude(s => s.StaffType)
                .Include(s => s.Staff)
                    .ThenInclude(s => s.Facility)
                        .ThenInclude(f => f.Branch)
                .Include(s => s.Staff)
                    .ThenInclude(s => s.Facility)
                        .ThenInclude(f => f.Area)
                .Include(s => s.Staff)
                    .ThenInclude(s => s.Facility)
                        .ThenInclude(f => f.FacilityType)
                .Include(s => s.Staff)
                    .ThenInclude(s => s.Facility)
                        .ThenInclude(f => f.FacilityCategory)
                            .ThenInclude(c => c.Sector)
                .Include(s => s.Staff)
                    .ThenInclude(s => s.Facility)
                        .ThenInclude(f => f.FacilityCategory)
                            .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                                .ThenInclude(l => l.FacilityCapability)
                .Include(s => s.ActivityLog)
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
