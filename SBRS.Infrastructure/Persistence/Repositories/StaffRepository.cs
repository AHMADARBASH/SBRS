using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class StaffRepository(AppDbContext db) : IStaffRepository
{
    public Task<StaffEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(db.Staff.AsNoTracking())
            .FirstOrDefaultAsync(s => s.Id == id && s.FacilityId == facilityId, ct);

    public Task<StaffEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        db.Staff.FirstOrDefaultAsync(s => s.Id == id && s.FacilityId == facilityId, ct);

    public async Task<IReadOnlyList<StaffEntity>> GetAllAsync(
        Guid facilityId, bool includeInactive, CancellationToken ct) =>
        await WithDetails(db.Staff.AsNoTracking())
            .Where(s => s.FacilityId == facilityId && (includeInactive || s.IsActive))
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToListAsync(ct);

    public Task<bool> HasActiveStaffAsync(Guid staffTypeId, CancellationToken ct) =>
        db.Staff.AnyAsync(s => s.StaffTypeId == staffTypeId && s.IsActive, ct);

    public Task AddAsync(StaffEntity staff, CancellationToken ct)
    {
        db.Staff.Add(staff);
        return Task.CompletedTask;
    }

    // the response nests the full staff type and the full facility (branch, area, type, category, sector, capabilities)
    private static IQueryable<StaffEntity> WithDetails(IQueryable<StaffEntity> query)
        => query.Include(s => s.StaffType)
                .Include(s => s.Facility)
                    .ThenInclude(f => f.Branch)
                .Include(s => s.Facility)
                    .ThenInclude(f => f.Area)
                .Include(s => s.Facility)
                    .ThenInclude(f => f.FacilityType)
                .Include(s => s.Facility)
                    .ThenInclude(f => f.FacilityCategory)
                        .ThenInclude(c => c.Sector)
                .Include(s => s.Facility)
                    .ThenInclude(f => f.FacilityCategory)
                        .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                            .ThenInclude(l => l.FacilityCapability);
}
