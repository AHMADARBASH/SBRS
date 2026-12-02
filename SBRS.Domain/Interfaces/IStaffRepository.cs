using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IStaffRepository
{
    Task<StaffEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<StaffEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<StaffEntity>> GetAllAsync(Guid facilityId, bool includeInactive, CancellationToken ct);
    Task<bool> HasActiveStaffAsync(Guid staffTypeId, CancellationToken ct);
    Task AddAsync(StaffEntity staff, CancellationToken ct);
}
