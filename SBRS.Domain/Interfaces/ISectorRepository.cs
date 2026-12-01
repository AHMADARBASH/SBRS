using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface ISectorRepository
{
    Task<SectorEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<SectorEntity>> GetAllAsync(CancellationToken ct);
    Task<bool> EnNameExistsAsync(string enName, Guid? excludeId, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task AddAsync(SectorEntity sector, CancellationToken ct);
}
