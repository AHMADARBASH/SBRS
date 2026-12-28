using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class MedicalServiceCategoryRepository(AppDbContext db) : IMedicalServiceCategoryRepository
{
    public Task<MedicalServiceCategoryEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.MedicalServiceCategories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<MedicalServiceCategoryEntity>> GetAllAsync(CancellationToken ct) =>
        await db.MedicalServiceCategories.AsNoTracking()
            .OrderBy(c => c.Code)
            .ToListAsync(ct);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) =>
        db.MedicalServiceCategories.AnyAsync(
            c => c.Code == code && (excludeId == null || c.Id != excludeId), ct);

    public Task AddAsync(MedicalServiceCategoryEntity category, CancellationToken ct)
    {
        db.MedicalServiceCategories.Add(category);
        return Task.CompletedTask;
    }
}
