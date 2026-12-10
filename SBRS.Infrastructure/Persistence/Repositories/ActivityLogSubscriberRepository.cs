using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class ActivityLogSubscriberRepository(AppDbContext db) : IActivityLogSubscriberRepository
{
    public Task<ActivityLogSubscriberEntity?> GetByIdAsync(
        Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.ActivityLogSubscribers.AsNoTracking())
            .FirstOrDefaultAsync(
                s => s.Id == id && s.ActivityLog.FacilityId == facilityId && s.IsActive, ct);

    public Task<ActivityLogSubscriberEntity?> GetByIdTrackedAsync(
        Guid id, Guid facilityId, CancellationToken ct) =>
        db.ActivityLogSubscribers.Include(s => s.ActivityLog)
            .ThenInclude(l => l.Activity)
                .ThenInclude(a => a.ActivityCategory)
            .FirstOrDefaultAsync(s => s.Id == id && s.ActivityLog.FacilityId == facilityId, ct);

    public async Task<IReadOnlyList<ActivityLogSubscriberEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct) =>
        await WithDetails(db.ActivityLogSubscribers.AsNoTracking())
            .Where(s => ids.Contains(s.Id))
            .ToListAsync(ct);

    public async Task<(IReadOnlyList<ActivityLogSubscriberEntity> Items, int TotalCount)>
        GetPagedByActivityLogAsync(
            Guid activityLogId, Guid facilityId, int page, int pageSize,
            bool includeInactive = false, CancellationToken ct = default)
    {
        var query = WithDetails(db.ActivityLogSubscribers.AsNoTracking())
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

    public Task<bool> ExistsAsync(Guid beneficiaryId, Guid activityLogId, CancellationToken ct) =>
        db.ActivityLogSubscribers.AnyAsync(
            s => s.BeneficiaryId == beneficiaryId && s.ActivityLogId == activityLogId && s.IsActive, ct);

    public Task AddAsync(
        ActivityLogSubscriberEntity activityLogSubscriber, CancellationToken ct)
    {
        db.ActivityLogSubscribers.Add(activityLogSubscriber);
        return Task.CompletedTask;
    }

    // the response nests the beneficiary and the full activity log (activity, category, sector, facility)
    private static IQueryable<ActivityLogSubscriberEntity> WithDetails(
        IQueryable<ActivityLogSubscriberEntity> query)
        => query.Include(s => s.Beneficiary)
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
