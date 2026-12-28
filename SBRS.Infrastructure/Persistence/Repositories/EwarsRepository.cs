using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class EwarsRepository(AppDbContext db) : IEwarsRepository
{
    public Task<EwarsEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Ewars.FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<EwarsEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return [];

        var idList = ids.Distinct().ToList();
        return await db.Ewars.AsNoTracking()
            .Where(e => idList.Contains(e.Id))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EwarsEntity>> GetAllAsync(CancellationToken ct) =>
        await db.Ewars.AsNoTracking()
            .OrderBy(e => e.Code)
            .ToListAsync(ct);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) =>
        db.Ewars.AnyAsync(
            e => e.Code == code && (excludeId == null || e.Id != excludeId), ct);

    public Task AddAsync(EwarsEntity ewars, CancellationToken ct)
    {
        db.Ewars.Add(ewars);
        return Task.CompletedTask;
    }
}
