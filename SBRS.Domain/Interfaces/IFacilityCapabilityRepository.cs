using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IFacilityCapabilityRepository
{
    Task<FacilityCapabilityEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<FacilityCapabilityEntity>> GetAllAsync(CancellationToken ct);
    Task<bool> ArNameExistsAsync(string arName, Guid? excludeId, CancellationToken ct);
    Task<bool> EnNameExistsAsync(string enName, Guid? excludeId, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task<bool> AllExistAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task AddAsync(FacilityCapabilityEntity capability, CancellationToken ct);
}
