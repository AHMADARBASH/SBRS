using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class FacilityCategoryRepository(AppDbContext db) : IFacilityCategoryRepository
{
    public Task<FacilityCategoryEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.FacilityCategories.AsNoTracking()
            .Include(c => c.Sector)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

    public Task<FacilityCategoryEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct) =>
        db.FacilityCategories.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

    public async Task<IReadOnlyList<FacilityCategoryEntity>> GetAllAsync(
        Guid? sectorId, bool? isActive, string? search, CancellationToken ct)
    {
        var query = db.FacilityCategories.AsNoTracking()
            .Include(c => c.Sector)
            .Where(c => !c.IsDeleted);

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
            c => c.Code == code && !c.IsDeleted && (excludeId == null || c.Id != excludeId), ct);

    public Task<bool> SectorExistsAsync(Guid sectorId, CancellationToken ct) =>
        db.Sectors.AnyAsync(s => s.Id == sectorId, ct);

    public Task<bool> HasFacilitiesAsync(Guid facilityCategoryId, CancellationToken ct) =>
        db.Facilities.AnyAsync(f => f.FacilityCategoryId == facilityCategoryId, ct);

    public Task AddAsync(FacilityCategoryEntity facilityCategory, CancellationToken ct)
    {
        db.FacilityCategories.Add(facilityCategory);
        return Task.CompletedTask;
    }
}
