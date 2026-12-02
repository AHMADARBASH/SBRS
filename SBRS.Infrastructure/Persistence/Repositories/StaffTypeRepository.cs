using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class StaffTypeRepository(AppDbContext db) : IStaffTypeRepository
{
    public Task<StaffTypeEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.StaffTypes.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<StaffTypeEntity>> GetAllAsync(bool includeInactive, CancellationToken ct) =>
        await db.StaffTypes.AsNoTracking()
            .Where(t => includeInactive || t.IsActive)
            .OrderBy(t => t.EnName)
            .ThenBy(t => t.ArName)
            .ToListAsync(ct);

    public Task<bool> ArNameExistsAsync(string arName, Guid? excludeId, CancellationToken ct) =>
        db.StaffTypes.AnyAsync(
            t => t.ArName == arName && (excludeId == null || t.Id != excludeId), ct);

    public Task<bool> EnNameExistsAsync(string enName, Guid? excludeId, CancellationToken ct) =>
        db.StaffTypes.AnyAsync(
            t => t.EnName == enName && (excludeId == null || t.Id != excludeId), ct);

    public Task AddAsync(StaffTypeEntity staffType, CancellationToken ct)
    {
        db.StaffTypes.Add(staffType);
        return Task.CompletedTask;
    }
}
