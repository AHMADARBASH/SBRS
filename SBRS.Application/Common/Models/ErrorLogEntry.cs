namespace SBRS.Application.Common.Models;

public sealed record ErrorLogEntry
{
    public required string TraceId { get; init; }
    public required int StatusCode { get; init; }
    public required string ExceptionType { get; init; }
    public required string Message { get; init; }
    public string? InnerExceptions { get; init; }
    public string? StackTrace { get; init; }

    public string? DatabaseSqlState { get; init; }
    public string? DatabaseConstraintName { get; init; }
    public string? DatabaseTableName { get; init; }
    public string? DatabaseColumnName { get; init; }
    public string? DatabaseDetail { get; init; }

    public string? HttpMethod { get; init; }
    public string? Path { get; init; }
    public string? QueryString { get; init; }
    public string? EndpointName { get; init; }
    public string? RequestBody { get; init; }

    public Guid? UserId { get; init; }
    public string? UserName { get; init; }
    public string? Roles { get; init; }
    public Guid? FacilityId { get; init; }
    public Guid? OrganizationId { get; init; }

    public string? IpAddress { get; init; }
    public string? UserAgent { get; init; }
    public string? EnvironmentName { get; init; }
    public string? MachineName { get; init; }
}
