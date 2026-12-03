using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class SubscriberRepository(AppDbContext db) : ISubscriberRepository
{
    public Task<SubscriberEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.Subscribers.AsNoTracking())
            .FirstOrDefaultAsync(s => s.Id == id && s.ActivityLog.FacilityId == facilityId, ct);

    public Task<SubscriberEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        db.Subscribers.Include(s => s.ActivityLog)
            .FirstOrDefaultAsync(s => s.Id == id && s.ActivityLog.FacilityId == facilityId, ct);

    public async Task<IReadOnlyList<SubscriberEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct) =>
        await db.Subscribers.AsNoTracking()
            .Where(s => ids.Contains(s.Id))
            .ToListAsync(ct);

    public async Task<(IReadOnlyList<SubscriberEntity> Items, int TotalCount)> GetPagedByActivityLogAsync(
        Guid activityLogId, Guid facilityId, int page, int pageSize, CancellationToken ct)
    {
        var query = WithDetails(db.Subscribers.AsNoTracking())
            .Where(s => s.ActivityLogId == activityLogId && s.ActivityLog.FacilityId == facilityId);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<bool> ExistsAsync(Guid beneficiaryId, Guid activityLogId, CancellationToken ct) =>
        db.Subscribers.AnyAsync(
            s => s.BeneficiaryId == beneficiaryId && s.ActivityLogId == activityLogId, ct);

    public Task AddAsync(SubscriberEntity subscriber, CancellationToken ct)
    {
        db.Subscribers.Add(subscriber);
        return Task.CompletedTask;
    }

    public void Remove(SubscriberEntity subscriber) => db.Subscribers.Remove(subscriber);

    // the response nests the beneficiary and the full activity log (activity, category, sector, facility)
    private static IQueryable<SubscriberEntity> WithDetails(IQueryable<SubscriberEntity> query)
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
