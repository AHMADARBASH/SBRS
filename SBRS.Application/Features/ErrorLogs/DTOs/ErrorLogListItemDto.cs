namespace SBRS.Application.Features.ErrorLogs.DTOs;

public sealed record ErrorLogListItemDto(
    Guid Id,
    DateTime CreatedAt,
    string TraceId,
    int StatusCode,
    string ExceptionType,
    string Message,
    string? HttpMethod,
    string? Path,
    string? EndpointName,
    Guid? UserId,
    string? UserName,
    Guid? FacilityId,
    Guid? OrganizationId,
    string? IpAddress,
    string? EnvironmentName);
