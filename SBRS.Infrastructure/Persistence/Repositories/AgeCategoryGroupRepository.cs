using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class AgeCategoryGroupRepository(AppDbContext db) : IAgeCategoryGroupRepository
{
    public Task<AgeCategoryGroupEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.AgeCategoryGroups.AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id, ct);

    public Task<AgeCategoryGroupEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct) =>
        db.AgeCategoryGroups.FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task<IReadOnlyList<AgeCategoryGroupEntity>> GetAllAsync(
        bool includeInactive, CancellationToken ct) =>
        await db.AgeCategoryGroups.AsNoTracking()
            .Where(g => includeInactive || g.IsActive)
            .OrderBy(g => g.EnName)
            .ThenBy(g => g.ArName)
            .ToListAsync(ct);

    public Task<bool> ArNameExistsAsync(string arName, Guid? excludeId, CancellationToken ct) =>
        db.AgeCategoryGroups.AnyAsync(
            g => g.ArName == arName && (excludeId == null || g.Id != excludeId), ct);

    public Task<bool> EnNameExistsAsync(string enName, Guid? excludeId, CancellationToken ct) =>
        db.AgeCategoryGroups.AnyAsync(
            g => g.EnName == enName && (excludeId == null || g.Id != excludeId), ct);

    public async Task AddAsync(AgeCategoryGroupEntity group, CancellationToken ct) =>
        await db.AgeCategoryGroups.AddAsync(group, ct);
}
