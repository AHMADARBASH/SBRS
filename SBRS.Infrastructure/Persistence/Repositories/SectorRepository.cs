using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class SectorRepository(AppDbContext db) : ISectorRepository
{
    public Task<SectorEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Sectors.FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<SectorEntity>> GetAllAsync(CancellationToken ct) =>
        await db.Sectors.AsNoTracking()
            .OrderBy(s => s.EnName)
            .ToListAsync(ct);

    public Task<bool> EnNameExistsAsync(string enName, Guid? excludeId, CancellationToken ct) =>
        db.Sectors.AnyAsync(
            s => s.EnName == enName && (excludeId == null || s.Id != excludeId), ct);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) =>
        db.Sectors.AnyAsync(
            s => s.Code == code && (excludeId == null || s.Id != excludeId), ct);

    public Task AddAsync(SectorEntity sector, CancellationToken ct)
    {
        db.Sectors.Add(sector);
        return Task.CompletedTask;
    }
}
