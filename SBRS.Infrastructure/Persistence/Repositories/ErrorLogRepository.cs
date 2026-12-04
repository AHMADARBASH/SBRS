using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class ErrorLogRepository(AppDbContext db) : IErrorLogRepository
{
    public Task<ErrorLogEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Errors.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<ErrorLogEntity?> GetByTraceIdAsync(string traceId, CancellationToken ct) =>
        db.Errors.AsNoTracking().FirstOrDefaultAsync(e => e.TraceId == traceId, ct);

    public async Task<(IReadOnlyList<ErrorLogEntity> Items, int TotalCount)> GetPagedAsync(
        DateTime? from,
        DateTime? to,
        Guid? userId,
        Guid? facilityId,
        int? statusCode,
        string? traceId,
        string? path,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var fromUtc = AsUtc(from);
        var toUtc = AsUtc(to);

        var query = db.Errors.AsNoTracking()
            .Where(e => fromUtc == null || e.CreatedAt >= fromUtc)
            .Where(e => toUtc == null || e.CreatedAt <= toUtc)
            .Where(e => userId == null || e.UserId == userId)
            .Where(e => facilityId == null || e.FacilityId == facilityId)
            .Where(e => statusCode == null || e.StatusCode == statusCode)
            .Where(e => traceId == null || e.TraceId == traceId)
            .Where(e => path == null || (e.Path != null && e.Path.Contains(path)));

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .ThenByDescending(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    private static DateTime? AsUtc(DateTime? value) => value switch
    {
        null => null,
        { Kind: DateTimeKind.Utc } v => v,
        { Kind: DateTimeKind.Local } v => v.ToUniversalTime(),
        var v => DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)
    };
}
