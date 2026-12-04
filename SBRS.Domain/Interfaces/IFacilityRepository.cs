using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IFacilityRepository
{
    Task<FacilityEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Same scope as <see cref="GetByIdAsync"/> but loads the branch, area, type, facility category and
    /// sector, capabilities and their links (through the facility category) navigations (read-only)
    /// so responses can embed the full references.
    /// </summary>
    Task<FacilityEntity?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);

    Task<List<FacilityEntity>> GetByBranchAsync(Guid branchId, bool includeInactive,
        Guid? facilityCategoryId, Guid? sectorId, CancellationToken ct = default);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct = default);
    Task<bool> HasActiveFacilitiesAsync(Guid branchId, CancellationToken ct = default);

    /// <summary>
    /// How many facilities exist in the given branch, including inactive ones
    /// (used to generate the next per-branch sequence).
    /// </summary>
    Task<int> CountByBranchAsync(Guid branchId, CancellationToken ct = default);

    /// <summary>Removes an unsaved (staged) row from the unit of work; used by the code-generation retry.</summary>
    void RemoveStaged(FacilityEntity facility);

    Task AddAsync(FacilityEntity facility, CancellationToken ct = default);
}
