using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class LabTestRepository(AppDbContext db) : ILabTestRepository
{
    public Task<LabTestEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.LabTests.FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<LabTestEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return [];

        var idList = ids.Distinct().ToList();
        return await db.LabTests.AsNoTracking()
            .Where(l => idList.Contains(l.Id))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<LabTestEntity>> GetAllAsync(CancellationToken ct) =>
        await db.LabTests.AsNoTracking()
            .OrderBy(l => l.Code)
            .ToListAsync(ct);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) =>
        db.LabTests.AnyAsync(
            l => l.Code == code && (excludeId == null || l.Id != excludeId), ct);

    public Task AddAsync(LabTestEntity labTest, CancellationToken ct)
    {
        db.LabTests.Add(labTest);
        return Task.CompletedTask;
    }
}
