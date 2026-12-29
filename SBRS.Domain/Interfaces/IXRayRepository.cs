using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IXRayRepository
{
    Task<XRayEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<XRayEntity>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<IReadOnlyList<XRayEntity>> GetAllAsync(CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task AddAsync(XRayEntity xRay, CancellationToken ct);
}
