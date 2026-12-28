using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IMedicalServiceCategoryRepository
{
    Task<MedicalServiceCategoryEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<MedicalServiceCategoryEntity>> GetAllAsync(CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task AddAsync(MedicalServiceCategoryEntity category, CancellationToken ct);
}
