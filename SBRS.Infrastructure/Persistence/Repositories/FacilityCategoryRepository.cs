using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class FacilityCategoryRepository(AppDbContext db) : IFacilityCategoryRepository
{
    public Task<FacilityCategoryEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.FacilityCategories.AsNoTracking()
            .Include(c => c.Sector)
            .Include(c => c.Capabilities.Where(l => l.IsActive))
                .ThenInclude(l => l.FacilityCapability)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<FacilityCategoryEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct) =>
        db.FacilityCategories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<FacilityCategoryEntity>> GetAllAsync(
        Guid? sectorId, bool? isActive, string? search, CancellationToken ct)
    {
        IQueryable<FacilityCategoryEntity> query = db.FacilityCategories.AsNoTracking()
            .Include(c => c.Sector)
            .Include(c => c.Capabilities.Where(l => l.IsActive))
                .ThenInclude(l => l.FacilityCapability);

        if (sectorId is { } sector)
            query = query.Where(c => c.SectorId == sector);

        if (isActive is { } active)
            query = query.Where(c => c.IsActive == active);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                c.ArName.StartsWith(term) || c.EnName.StartsWith(term) || c.Code.StartsWith(term));
        }

        return await query
            .OrderBy(c => c.ArName)
            .ThenBy(c => c.EnName)
            .ToListAsync(ct);
    }

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) =>
        db.FacilityCategories.AnyAsync(
            c => c.Code == code && c.IsActive && (excludeId == null || c.Id != excludeId), ct);

    public Task<bool> SectorExistsAsync(Guid sectorId, CancellationToken ct) =>
        db.Sectors.AnyAsync(s => s.Id == sectorId, ct);

    public Task<bool> HasFacilitiesAsync(Guid facilityCategoryId, CancellationToken ct) =>
        db.Facilities.AnyAsync(f => f.FacilityCategoryId == facilityCategoryId, ct);

    public async Task SetCapabilitiesAsync(
        Guid facilityCategoryId, IReadOnlyCollection<Guid> capabilityIds, CancellationToken ct)
    {
        var links = await db.FacilityCategoryCapabilities
            .Where(l => l.FacilityCategoryId == facilityCategoryId)
            .ToListAsync(ct);

        foreach (var capabilityId in capabilityIds)
        {
            var link = links.FirstOrDefault(l => l.FacilityCapabilityId == capabilityId);

            if (link is null)
                db.FacilityCategoryCapabilities.Add(
                    new FacilityCategoryCapabilityEntity(facilityCategoryId, capabilityId));
            else if (!link.IsActive)
                link.Activate();
        }

        foreach (var link in links.Where(l => l.IsActive && !capabilityIds.Contains(l.FacilityCapabilityId)))
            link.Deactivate();
    }

    public Task AddAsync(FacilityCategoryEntity facilityCategory, CancellationToken ct)
    {
        db.FacilityCategories.Add(facilityCategory);
        return Task.CompletedTask;
    }
}
