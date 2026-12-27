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
        EnrolledIn(facilityId).AsNoTracking()
            .Include(v => v.Beneficiary)
            .FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task<(IReadOnlyList<VisitEntity> Items, int TotalCount)> GetPagedAsync(Guid facilityId,
        Guid? beneficiaryId, int page, int pageSize, CancellationToken ct)
    {
        var query = EnrolledIn(facilityId).AsNoTracking()
            .Where(v => beneficiaryId == null || v.BeneficiaryId == beneficiaryId)
            .Include(v => v.Beneficiary);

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
