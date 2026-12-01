using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class SectorRepository(AppDbContext db) : ISectorRepository
{
    public Task<SectorEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Sectors.AsNoTracking()
            .Include(s => s.FacilityCategory)
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, ct);

    public Task<SectorEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct) =>
        db.Sectors.FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, ct);

    public async Task<IReadOnlyList<SectorEntity>> GetAllAsync(
        Guid? facilityCategoryId, bool? isActive, string? search, CancellationToken ct)
    {
        var query = db.Sectors.AsNoTracking()
            .Include(s => s.FacilityCategory)
            .Where(s => !s.IsDeleted);

        if (facilityCategoryId is { } categoryId)
            query = query.Where(s => s.FacilityCategoryId == categoryId);

        if (isActive is { } active)
            query = query.Where(s => s.IsActive == active);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s =>
                s.ArName.StartsWith(term) || s.EnName.StartsWith(term) || s.Code.StartsWith(term));
        }

        return await query
            .OrderBy(s => s.ArName)
            .ThenBy(s => s.EnName)
            .ToListAsync(ct);
    }

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) =>
        db.Sectors.AnyAsync(
            s => s.Code == code && !s.IsDeleted && (excludeId == null || s.Id != excludeId), ct);

    public Task<bool> FacilityCategoryExistsAsync(Guid facilityCategoryId, CancellationToken ct) =>
        db.FacilityCategories.AnyAsync(c => c.Id == facilityCategoryId, ct);

    public Task<bool> HasFacilitiesAsync(Guid sectorId, CancellationToken ct) =>
        db.Facilities.AnyAsync(f => f.SectorId == sectorId, ct);

    public Task AddAsync(SectorEntity sector, CancellationToken ct)
    {
        db.Sectors.Add(sector);
        return Task.CompletedTask;
    }
}
