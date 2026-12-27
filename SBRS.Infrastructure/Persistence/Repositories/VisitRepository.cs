using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class VisitRepository(AppDbContext db) : IVisitRepository
{
    // Read scope follows the beneficiary's active enrollment at the user's facility,
    // not the facility where the visit took place.
    private IQueryable<VisitEntity> EnrolledIn(Guid facilityId) =>
        db.Visits.Where(v => v.IsActive && db.FacilityBeneficiaries.Any(e =>
            e.FacilityId == facilityId && e.IsActive &&
            (e.BeneficiaryId == v.BeneficiaryId ||
             // visits still attached to a duplicate merged into the enrolled survivor
             db.Beneficiaries.Any(b => b.Id == v.BeneficiaryId &&
                 b.MergedIntoBeneficiaryId == e.BeneficiaryId))));

    public Task<VisitEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        db.Visits
            .Include(v => v.Beneficiary)
            .FirstOrDefaultAsync(v => v.Id == id && v.FacilityId == facilityId && v.IsActive, ct);

    public Task<VisitEntity?> GetByIdForReadAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(EnrolledIn(facilityId).AsNoTracking())
            .FirstOrDefaultAsync(v => v.Id == id, ct);

    public Task<VisitEntity?> GetByIdWithDetailsAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.Visits.AsNoTracking())
            .FirstOrDefaultAsync(v => v.Id == id && v.FacilityId == facilityId && v.IsActive, ct);

    public async Task<(IReadOnlyList<VisitEntity> Items, int TotalCount)> GetPagedAsync(Guid facilityId,
        Guid? beneficiaryId, int page, int pageSize, CancellationToken ct)
    {
        var query = WithDetails(EnrolledIn(facilityId).AsNoTracking())
            .Where(v => beneficiaryId == null || v.BeneficiaryId == beneficiaryId);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(v => v.VisitDate)
            .ThenByDescending(v => v.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<bool> ExistsActiveOnDateAsync(Guid facilityId, Guid beneficiaryId, DateOnly visitDate,
        Guid? excludeId, CancellationToken ct) =>
        db.Visits.AnyAsync(v => v.FacilityId == facilityId && v.BeneficiaryId == beneficiaryId &&
                                v.VisitDate == visitDate && v.IsActive &&
                                (excludeId == null || v.Id != excludeId), ct);

    public async Task AddAsync(VisitEntity visit, CancellationToken ct) =>
        await db.Visits.AddAsync(visit, ct);

    // the response nests the full beneficiary and the full facility (branch, area, type, category, sector, capabilities).
    // No IsActive or facility-scope predicate on the facility: historical visits keep their deactivated facility.
    private static IQueryable<VisitEntity> WithDetails(IQueryable<VisitEntity> query)
        => query.Include(v => v.Beneficiary)
                .Include(v => v.Facility)
                    .ThenInclude(f => f.Branch)
                .Include(v => v.Facility)
                    .ThenInclude(f => f.Area)
                .Include(v => v.Facility)
                    .ThenInclude(f => f.FacilityType)
                .Include(v => v.Facility)
                    .ThenInclude(f => f.FacilityCategory)
                        .ThenInclude(c => c.Sector)
                .Include(v => v.Facility)
                    .ThenInclude(f => f.FacilityCategory)
                        .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                            .ThenInclude(l => l.FacilityCapability);
}
