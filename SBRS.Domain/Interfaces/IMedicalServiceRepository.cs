using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IMedicalServiceRepository
{
    Task<MedicalServiceEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<MedicalServiceEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<MedicalServiceEntity>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<IReadOnlyList<MedicalServiceEntity>> GetAllAsync(
        bool includeInactive, Guid? categoryId, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task AddAsync(MedicalServiceEntity service, CancellationToken ct);
}
