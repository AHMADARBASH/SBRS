using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IEwarsRepository
{
    Task<EwarsEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<EwarsEntity>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<IReadOnlyList<EwarsEntity>> GetAllAsync(CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task AddAsync(EwarsEntity ewars, CancellationToken ct);
}
