using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class XRayRepository(AppDbContext db) : IXRayRepository
{
    public Task<XRayEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.XRays.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<XRayEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return [];

        var idList = ids.Distinct().ToList();
        return await db.XRays.AsNoTracking()
            .Where(x => idList.Contains(x.Id))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<XRayEntity>> GetAllAsync(CancellationToken ct) =>
        await db.XRays.AsNoTracking()
            .OrderBy(x => x.Code)
            .ToListAsync(ct);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) =>
        db.XRays.AnyAsync(
            x => x.Code == code && (excludeId == null || x.Id != excludeId), ct);

    public Task AddAsync(XRayEntity xRay, CancellationToken ct)
    {
        db.XRays.Add(xRay);
        return Task.CompletedTask;
    }
}
