using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Models;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Services;

public sealed class ErrorLogWriter(
    IServiceScopeFactory scopeFactory,
    ILogger<ErrorLogWriter> logger) : IErrorLogWriter
{
    public async Task WriteAsync(ErrorLogEntry e, CancellationToken ct)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var entity = new ErrorLogEntity(
                e.TraceId, e.StatusCode, e.ExceptionType, e.Message,
                e.InnerExceptions, e.StackTrace,
                e.DatabaseSqlState, e.DatabaseConstraintName, e.DatabaseTableName,
                e.DatabaseColumnName, e.DatabaseDetail,
                e.HttpMethod, e.Path, e.QueryString, e.EndpointName, e.RequestBody,
                e.UserId, e.UserName, e.Roles, e.FacilityId, e.OrganizationId,
                e.IpAddress, e.UserAgent, e.EnvironmentName, e.MachineName);

            await db.Errors.AddAsync(entity, ct);
            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to persist the error log for trace {TraceId}.", e.TraceId);
        }
    }
}
