using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IActivityLogStaffAttendanceRepository
{
    Task<ActivityLogStaffAttendanceEntity?> GetByIdAsync(
        Guid id, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogStaffAttendanceEntity>> GetByActivityLogSessionAsync(
        Guid activityLogSessionId, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogStaffAttendanceEntity>> GetForUpdateAsync(
        Guid activityLogSessionId, IReadOnlyCollection<Guid> activityLogStaffIds,
        CancellationToken ct);
    Task<IReadOnlyList<ActivityLogStaffAttendanceEntity>>
        GetByActivityLogSessionAndActivityLogStaffIdsAsync(
            Guid activityLogSessionId, IReadOnlyCollection<Guid> activityLogStaffIds,
            CancellationToken ct);
    Task AddRangeAsync(
        IReadOnlyList<ActivityLogStaffAttendanceEntity> rows, CancellationToken ct);
    Task RemoveByActivityLogStaffIdAsync(Guid activityLogStaffId, CancellationToken ct);
}
