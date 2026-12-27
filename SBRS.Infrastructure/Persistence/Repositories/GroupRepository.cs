using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class GroupRepository(AppDbContext db) : IGroupRepository
{
    public Task<GroupEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        db.Groups.FirstOrDefaultAsync(g => g.Id == id && g.FacilityId == facilityId, ct);

    public Task<GroupEntity?> GetByIdWithDetailsAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.Groups.AsNoTracking())
            .FirstOrDefaultAsync(g => g.Id == id && g.FacilityId == facilityId, ct);

    public async Task<(IReadOnlyList<GroupEntity> Items, int TotalCount)> GetPagedAsync(
        Guid facilityId, int page, int pageSize, CancellationToken ct)
    {
        var query = WithDetails(db.Groups.AsNoTracking())
            .Where(g => g.FacilityId == facilityId);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(g => g.EnName)
            .ThenBy(g => g.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<GroupEntity?> GetByBeneficiaryAndFacilityAsync(
        Guid beneficiaryId, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.Groups.AsNoTracking()
                .Where(g => g.FacilityId == facilityId &&
                            db.BeneficiaryGroups.Any(m => m.GroupId == g.Id &&
                                m.BeneficiaryId == beneficiaryId && m.FacilityId == facilityId)))
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyDictionary<Guid, int>> GetMemberCountsAsync(
        IReadOnlyCollection<Guid> groupIds, CancellationToken ct)
    {
        if (groupIds.Count == 0) return new Dictionary<Guid, int>();

        var ids = groupIds.Distinct().ToList();
        var counts = await db.BeneficiaryGroups.AsNoTracking()
            .Where(m => ids.Contains(m.GroupId))
            .GroupBy(m => m.GroupId)
            .Select(g => new { GroupId = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return counts.ToDictionary(x => x.GroupId, x => x.Count);
    }

    public Task<bool> ArNameExistsAsync(Guid facilityId, string arName,
        Guid? excludeId, CancellationToken ct) =>
        db.Groups.AnyAsync(g => g.FacilityId == facilityId && g.ArName == arName &&
                                (excludeId == null || g.Id != excludeId), ct);

    public Task<bool> EnNameExistsAsync(Guid facilityId, string enName,
        Guid? excludeId, CancellationToken ct) =>
        db.Groups.AnyAsync(g => g.FacilityId == facilityId && g.EnName == enName &&
                                (excludeId == null || g.Id != excludeId), ct);

    public async Task AddAsync(GroupEntity group, CancellationToken ct) =>
        await db.Groups.AddAsync(group, ct);

    public Task DeleteAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        db.Groups.Where(g => g.Id == id && g.FacilityId == facilityId)
            .ExecuteDeleteAsync(ct);

    // everything embedded in FacilityDto must be loaded explicitly: lazy loading is not enabled
    internal static IQueryable<GroupEntity> WithDetails(IQueryable<GroupEntity> query)
        => query.Include(g => g.Facility)
                    .ThenInclude(f => f.Branch)
                .Include(g => g.Facility)
                    .ThenInclude(f => f.Area)
                .Include(g => g.Facility)
                    .ThenInclude(f => f.FacilityType)
                .Include(g => g.Facility)
                    .ThenInclude(f => f.FacilityCategory)
                        .ThenInclude(c => c.Sector)
                .Include(g => g.Facility)
                    .ThenInclude(f => f.FacilityCategory)
                        .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                            .ThenInclude(l => l.FacilityCapability);
}
