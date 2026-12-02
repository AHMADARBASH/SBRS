using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IFacilityCategoryRepository
{
    Task<FacilityCategoryEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<FacilityCategoryEntity?> GetByIdTrackedAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<FacilityCategoryEntity>> GetAllAsync(
        Guid? sectorId, bool? isActive, string? search, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task<bool> SectorExistsAsync(Guid sectorId, CancellationToken ct);
    Task<bool> HasFacilitiesAsync(Guid facilityCategoryId, CancellationToken ct);
    Task SetCapabilitiesAsync(Guid facilityCategoryId, IReadOnlyCollection<Guid> capabilityIds, CancellationToken ct);
    Task AddAsync(FacilityCategoryEntity facilityCategory, CancellationToken ct);
}
