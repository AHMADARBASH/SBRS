using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IActivityLogStaffRepository
{
    Task<ActivityLogStaffEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<ActivityLogStaffEntity?> GetByIdTrackedAsync(
        Guid id, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogStaffEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<(IReadOnlyList<ActivityLogStaffEntity> Items, int TotalCount)>
        GetPagedByActivityLogAsync(
            Guid activityLogId, Guid facilityId, int page, int pageSize, CancellationToken ct);
    Task<bool> ExistsAsync(Guid staffId, Guid activityLogId, CancellationToken ct);
    Task AddAsync(ActivityLogStaffEntity activityLogStaff, CancellationToken ct);
    void Remove(ActivityLogStaffEntity activityLogStaff);
}
