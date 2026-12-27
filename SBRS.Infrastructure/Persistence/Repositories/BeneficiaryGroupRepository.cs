using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class BeneficiaryGroupRepository(AppDbContext db) : IBeneficiaryGroupRepository
{
    public Task<BeneficiaryGroupEntity?> GetAsync(Guid groupId, Guid beneficiaryId,
        Guid facilityId, CancellationToken ct) =>
        db.BeneficiaryGroups.FirstOrDefaultAsync(m =>
            m.GroupId == groupId && m.BeneficiaryId == beneficiaryId && m.FacilityId == facilityId, ct);

    public async Task<IReadOnlyList<BeneficiaryGroupEntity>> GetByIdsWithBeneficiaryAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return [];

        var requested = ids.Distinct().ToList();
        return await db.BeneficiaryGroups.AsNoTracking()
            .Include(m => m.Beneficiary)
            .Where(m => requested.Contains(m.Id))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlySet<Guid>> GetExistingBeneficiaryIdsAsync(
        Guid facilityId, IReadOnlyCollection<Guid> beneficiaryIds, CancellationToken ct)
    {
        if (beneficiaryIds.Count == 0) return new HashSet<Guid>();

        var ids = beneficiaryIds.Distinct().ToList();
        var existing = await db.BeneficiaryGroups.AsNoTracking()
            .Where(m => m.FacilityId == facilityId && ids.Contains(m.BeneficiaryId))
            .Select(m => m.BeneficiaryId)
            .Distinct()
            .ToListAsync(ct);

        return existing.ToHashSet();
    }

    public async Task<(IReadOnlyList<BeneficiaryEntity> Items, int TotalCount)> GetPagedByGroupAsync(
        Guid groupId, Guid facilityId, int page, int pageSize, CancellationToken ct)
    {
        // Same DTO as Beneficiaries GetAll; only active, non-merged beneficiaries enrolled through
        // this group's membership. Computed on the joined query so the total matches the page.
        var query =
            from membership in db.BeneficiaryGroups.AsNoTracking()
            join beneficiary in db.Beneficiaries.AsNoTracking()
                on membership.BeneficiaryId equals beneficiary.Id
            where membership.GroupId == groupId && membership.FacilityId == facilityId &&
                  beneficiary.IsActive && beneficiary.MergedIntoBeneficiaryId == null
            select new { Membership = membership, Beneficiary = beneficiary };

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.Membership.CreatedAt)
            .ThenBy(x => x.Membership.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => x.Beneficiary)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task AddRangeAsync(IReadOnlyCollection<BeneficiaryGroupEntity> memberships,
        CancellationToken ct) =>
        await db.BeneficiaryGroups.AddRangeAsync(memberships, ct);

    public void Remove(BeneficiaryGroupEntity membership) =>
        db.BeneficiaryGroups.Remove(membership);

    public Task DeleteByGroupIdAsync(Guid groupId, Guid facilityId, CancellationToken ct) =>
        db.BeneficiaryGroups.Where(m => m.GroupId == groupId && m.FacilityId == facilityId)
            .ExecuteDeleteAsync(ct);
}
