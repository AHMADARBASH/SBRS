using SBRS.Domain.Common;

namespace SBRS.Domain.Entities;

public class ErrorLogEntity : BaseEntity
{
    private ErrorLogEntity() { }   // EF

    public ErrorLogEntity(
        string traceId,
        int statusCode,
        string exceptionType,
        string message,
        string? innerExceptions = null,
        string? stackTrace = null,
        string? databaseSqlState = null,
        string? databaseConstraintName = null,
        string? databaseTableName = null,
        string? databaseColumnName = null,
        string? databaseDetail = null,
        string? httpMethod = null,
        string? path = null,
        string? queryString = null,
        string? endpointName = null,
        string? requestBody = null,
        Guid? userId = null,
        string? userName = null,
        string? roles = null,
        Guid? facilityId = null,
        Guid? organizationId = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? environmentName = null,
        string? machineName = null)
    {
        TraceId = traceId;
        StatusCode = statusCode;
        ExceptionType = exceptionType;
        Message = message;
        InnerExceptions = innerExceptions;
        StackTrace = stackTrace;
        DatabaseSqlState = databaseSqlState;
        DatabaseConstraintName = databaseConstraintName;
        DatabaseTableName = databaseTableName;
        DatabaseColumnName = databaseColumnName;
        DatabaseDetail = databaseDetail;
        HttpMethod = httpMethod;
        Path = path;
        QueryString = queryString;
        EndpointName = endpointName;
        RequestBody = requestBody;
        UserId = userId;
        UserName = userName;
        Roles = roles;
        FacilityId = facilityId;
        OrganizationId = organizationId;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        EnvironmentName = environmentName;
        MachineName = machineName;
    }

    public string TraceId { get; private set; } = default!;
    public int StatusCode { get; private set; }
    public string ExceptionType { get; private set; } = default!;
    public string Message { get; private set; } = default!;
    public string? InnerExceptions { get; private set; }
    public string? StackTrace { get; private set; }

    public string? DatabaseSqlState { get; private set; }
    public string? DatabaseConstraintName { get; private set; }
    public string? DatabaseTableName { get; private set; }
    public string? DatabaseColumnName { get; private set; }
    public string? DatabaseDetail { get; private set; }

    public string? HttpMethod { get; private set; }
    public string? Path { get; private set; }
    public string? QueryString { get; private set; }
    public string? EndpointName { get; private set; }
    public string? RequestBody { get; private set; }

    public Guid? UserId { get; private set; }
    public string? UserName { get; private set; }
    public string? Roles { get; private set; }
    public Guid? FacilityId { get; private set; }
    public Guid? OrganizationId { get; private set; }

    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public string? EnvironmentName { get; private set; }
    public string? MachineName { get; private set; }
}
