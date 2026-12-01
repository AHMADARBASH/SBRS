using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface ISectorRepository
{
    Task<SectorEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<SectorEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<SectorEntity>> GetAllAsync(
        Guid? facilityCategoryId, bool? isActive, string? search, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task<bool> FacilityCategoryExistsAsync(Guid facilityCategoryId, CancellationToken ct);
    Task<bool> HasFacilitiesAsync(Guid sectorId, CancellationToken ct);
    Task AddAsync(SectorEntity sector, CancellationToken ct);
}
