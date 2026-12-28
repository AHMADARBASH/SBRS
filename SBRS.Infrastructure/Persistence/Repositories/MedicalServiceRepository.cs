using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class MedicalServiceRepository(AppDbContext db) : IMedicalServiceRepository
{
    public Task<MedicalServiceEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.MedicalServices.AsNoTracking()
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<MedicalServiceEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct) =>
        db.MedicalServices
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<MedicalServiceEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        if (ids.Count == 0) return [];

        var idList = ids.Distinct().ToList();
        return await db.MedicalServices.AsNoTracking()
            .Include(s => s.Category)
            .Where(s => idList.Contains(s.Id))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<MedicalServiceEntity>> GetAllAsync(
        bool includeInactive, Guid? categoryId, CancellationToken ct) =>
        await db.MedicalServices.AsNoTracking()
            .Include(s => s.Category)
            .Where(s => includeInactive || s.IsActive)
            .Where(s => categoryId == null || s.CategoryId == categoryId)
            .OrderBy(s => s.Code)
            .ToListAsync(ct);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) =>
        db.MedicalServices.AnyAsync(
            s => s.Code == code && (excludeId == null || s.Id != excludeId), ct);

    public Task AddAsync(MedicalServiceEntity service, CancellationToken ct)
    {
        db.MedicalServices.Add(service);
        return Task.CompletedTask;
    }
}
