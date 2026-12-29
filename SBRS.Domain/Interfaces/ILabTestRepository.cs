using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface ILabTestRepository
{
    Task<LabTestEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<LabTestEntity>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<IReadOnlyList<LabTestEntity>> GetAllAsync(CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task AddAsync(LabTestEntity labTest, CancellationToken ct);
}
