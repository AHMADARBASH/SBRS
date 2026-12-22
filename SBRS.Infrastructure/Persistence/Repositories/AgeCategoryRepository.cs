using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class AgeCategoryRepository(AppDbContext db) : IAgeCategoryRepository
{
    private static IQueryable<AgeCategoryEntity> WithGroup(IQueryable<AgeCategoryEntity> query) =>
        query.Include(c => c.AgeCategoryGroup);

    public Task<AgeCategoryEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        WithGroup(db.AgeCategories.AsNoTracking())
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<AgeCategoryEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct) =>
        db.AgeCategories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<AgeCategoryEntity>> GetAllAsync(CancellationToken ct) =>
        await WithGroup(db.AgeCategories.AsNoTracking())
            .OrderBy(c => c.AgeCategoryGroup.EnName)
            .ThenBy(c => c.From)
            .ThenBy(c => c.To)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<AgeCategoryEntity>> GetByGroupIdAsync(
        Guid ageCategoryGroupId, CancellationToken ct) =>
        await WithGroup(db.AgeCategories.AsNoTracking())
            .Where(c => c.AgeCategoryGroupId == ageCategoryGroupId)
            .OrderBy(c => c.From)
            .ThenBy(c => c.To)
            .ToListAsync(ct);

    public Task<bool> ArNameExistsAsync(Guid ageCategoryGroupId, string arName,
        Guid? excludeId, CancellationToken ct) =>
        db.AgeCategories.AnyAsync(
            c => c.AgeCategoryGroupId == ageCategoryGroupId && c.ArName == arName &&
                 (excludeId == null || c.Id != excludeId), ct);

    public Task<bool> EnNameExistsAsync(Guid ageCategoryGroupId, string enName,
        Guid? excludeId, CancellationToken ct) =>
        db.AgeCategories.AnyAsync(
            c => c.AgeCategoryGroupId == ageCategoryGroupId && c.EnName == enName &&
                 (excludeId == null || c.Id != excludeId), ct);

    public Task<bool> HasOverlappingRangeAsync(Guid ageCategoryGroupId, int from, int to,
        Guid? excludeId, CancellationToken ct) =>
        db.AgeCategories.AnyAsync(
            c => c.AgeCategoryGroupId == ageCategoryGroupId && c.From <= to && from <= c.To &&
                 (excludeId == null || c.Id != excludeId), ct);

    public async Task AddAsync(AgeCategoryEntity category, CancellationToken ct) =>
        await db.AgeCategories.AddAsync(category, ct);

    public Task DeleteAsync(AgeCategoryEntity category, CancellationToken ct)
    {
        db.AgeCategories.Remove(category);
        return Task.CompletedTask;
    }
}
