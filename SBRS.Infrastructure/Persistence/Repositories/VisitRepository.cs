using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class VisitRepository(AppDbContext db) : IVisitRepository
{
    private static IQueryable<VisitEntity> WithDetails(IQueryable<VisitEntity> query) =>
        query.Include(v => v.Beneficiary)
             .Include(v => v.Facility).ThenInclude(f => f.Branch)
             .Include(v => v.Facility).ThenInclude(f => f.Area)
             .Include(v => v.Facility).ThenInclude(f => f.FacilityType)
             .Include(v => v.Facility).ThenInclude(f => f.FacilityCategory).ThenInclude(c => c.Sector)
             .Include(v => v.Facility).ThenInclude(f => f.FacilityCategory)
                 .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                     .ThenInclude(l => l.FacilityCapability);

    // Read scope follows the beneficiary's active enrollment at the user's facility,
    // not the facility where the visit took place.
    private IQueryable<VisitEntity> EnrolledIn(Guid facilityId) =>
        db.Visits.Where(v => v.IsActive && db.FacilityBeneficiaries.Any(e =>
            e.BeneficiaryId == v.BeneficiaryId && e.FacilityId == facilityId && e.IsActive));

    public Task<VisitEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.Visits)
            .FirstOrDefaultAsync(v => v.Id == id && v.FacilityId == facilityId && v.IsActive, ct);

    public Task<VisitEntity?> GetByIdForReadAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(EnrolledIn(facilityId).AsNoTracking())
            .FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task<(IReadOnlyList<VisitEntity> Items, int TotalCount)> GetPagedAsync(Guid facilityId,
        Guid? beneficiaryId, int page, int pageSize, CancellationToken ct)
    {
        var query = WithDetails(beneficiaryId is null
                ? db.Visits.AsNoTracking().Where(v => v.FacilityId == facilityId && v.IsActive)
                : EnrolledIn(facilityId).AsNoTracking().Where(v => v.BeneficiaryId == beneficiaryId));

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
}
