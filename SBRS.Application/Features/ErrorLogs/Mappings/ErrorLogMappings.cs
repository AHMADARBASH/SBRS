using SBRS.Application.Features.ErrorLogs.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ErrorLogs.Mappings;

public static class ErrorLogMappings
{
    public static ErrorLogListItemDto ToListItemDto(this ErrorLogEntity e) =>
        new(e.Id, e.CreatedAt, e.TraceId, e.StatusCode, e.ExceptionType, e.Message,
            e.HttpMethod, e.Path, e.EndpointName, e.UserId, e.UserName, e.FacilityId,
            e.OrganizationId, e.IpAddress, e.EnvironmentName);

    public static ErrorLogDto ToDto(this ErrorLogEntity e) =>
        new(e.Id, e.CreatedAt, e.TraceId, e.StatusCode, e.ExceptionType, e.Message,
            e.InnerExceptions, e.StackTrace, e.DatabaseSqlState, e.DatabaseConstraintName,
            e.DatabaseTableName, e.DatabaseColumnName, e.DatabaseDetail, e.HttpMethod,
            e.Path, e.QueryString, e.EndpointName, e.RequestBody, e.UserId, e.UserName,
            e.Roles, e.FacilityId, e.OrganizationId, e.IpAddress, e.UserAgent,
            e.EnvironmentName, e.MachineName);
}
