using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IActivityLogAttendanceRepository
{
    Task<ActivityLogAttendanceEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogAttendanceEntity>> GetBySessionAsync(
        Guid sessionId, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogAttendanceEntity>> GetForUpdateAsync(
        Guid sessionId, IReadOnlyCollection<Guid> subscriberIds, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogAttendanceEntity>> GetBySessionAndSubscriberIdsAsync(
        Guid sessionId, IReadOnlyCollection<Guid> subscriberIds, CancellationToken ct);
    Task AddRangeAsync(IReadOnlyList<ActivityLogAttendanceEntity> rows, CancellationToken ct);
    Task RemoveBySubscriberIdAsync(Guid subscriberId, CancellationToken ct);
}
