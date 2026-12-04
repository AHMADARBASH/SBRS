using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IErrorLogRepository
{
    Task<ErrorLogEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ErrorLogEntity?> GetByTraceIdAsync(string traceId, CancellationToken ct);
    Task<(IReadOnlyList<ErrorLogEntity> Items, int TotalCount)> GetPagedAsync(
        DateTime? from,
        DateTime? to,
        Guid? userId,
        Guid? facilityId,
        int? statusCode,
        string? traceId,
        string? path,
        int page,
        int pageSize,
        CancellationToken ct);
}
