using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class FacilityCapabilityRepository(AppDbContext db) : IFacilityCapabilityRepository
{
    public Task<FacilityCapabilityEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.FacilityCapabilities.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<FacilityCapabilityEntity>> GetAllAsync(CancellationToken ct) =>
        await db.FacilityCapabilities.AsNoTracking()
            .OrderBy(c => c.ArName)
            .ThenBy(c => c.EnName)
            .ToListAsync(ct);

    public Task<bool> ArNameExistsAsync(string arName, Guid? excludeId, CancellationToken ct) =>
        db.FacilityCapabilities.AnyAsync(
            c => c.ArName == arName && (excludeId == null || c.Id != excludeId), ct);

    public Task<bool> EnNameExistsAsync(string enName, Guid? excludeId, CancellationToken ct) =>
        db.FacilityCapabilities.AnyAsync(
            c => c.EnName == enName && (excludeId == null || c.Id != excludeId), ct);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) =>
        db.FacilityCapabilities.AnyAsync(
            c => c.Code == code && (excludeId == null || c.Id != excludeId), ct);

    public async Task<bool> AllExistAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        var distinctIds = ids.Distinct().ToList();
        var existing = await db.FacilityCapabilities.CountAsync(c => distinctIds.Contains(c.Id), ct);
        return existing == distinctIds.Count;
    }

    public Task AddAsync(FacilityCapabilityEntity capability, CancellationToken ct)
    {
        db.FacilityCapabilities.Add(capability);
        return Task.CompletedTask;
    }
}
