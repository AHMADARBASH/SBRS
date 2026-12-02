using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IStaffTypeRepository
{
    Task<StaffTypeEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<StaffTypeEntity>> GetAllAsync(bool includeInactive, CancellationToken ct);
    Task<bool> ArNameExistsAsync(string arName, Guid? excludeId, CancellationToken ct);
    Task<bool> EnNameExistsAsync(string enName, Guid? excludeId, CancellationToken ct);
    Task AddAsync(StaffTypeEntity staffType, CancellationToken ct);
}
