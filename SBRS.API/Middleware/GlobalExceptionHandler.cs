using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Models;
using SBRS.Domain.Constants;
using SBRS.Domain.Exceptions;

namespace SBRS.Middleware;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IErrorLogWriter errorLogWriter,
    IWebHostEnvironment environment) : IExceptionHandler
{
    private const string GenericServerErrorDetail =
        "An unexpected error occurred. Please contact support with the trace id.";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        int status;
        string title;
        IDictionary<string, string[]>? errors = null;

        switch (exception)
        {
            case ValidationException ve:
                status = StatusCodes.Status400BadRequest;
                title = "Validation failed";
                errors = ve.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                break;
            case NotFoundException:
                status = StatusCodes.Status404NotFound;
                title = "Not found";
                break;
            case ConflictException:
                status = StatusCodes.Status409Conflict;
                title = "Conflict";
                break;
            case ForbiddenException:
                status = StatusCodes.Status403Forbidden;
                title = "Forbidden";
                break;
            case DomainException:
                status = StatusCodes.Status400BadRequest;
                title = "Business rule violated";
                break;
            case UniqueViolationException:
                // Unique index race (e.g. two branch codes created at the same moment).
                status = StatusCodes.Status409Conflict;
                title = "This record was just created by someone else. Retry with a different value.";
                break;
            case DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }:
                // Unique index race (e.g. two simultaneous registrations of the same person).
                status = StatusCodes.Status409Conflict;
                title = "This record was just created by someone else. Search again and retry.";
                break;
            case PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation }:
            case DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation } }:
                // A referenced entity is missing or still has dependent records.
                status = StatusCodes.Status409Conflict;
                title = "The record is referenced by another record.";
                break;
            case UnauthorizedException:
                status = StatusCodes.Status401Unauthorized;
                title = "Unauthorized";
                break;
            default:
                logger.LogError(exception, "Unhandled exception");
                status = StatusCodes.Status500InternalServerError;
                title = "An unexpected error occurred";
                break;
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status == StatusCodes.Status500InternalServerError
                ? GenericServerErrorDetail
                : exception.Message
        };
        if (errors is not null)
            problem.Extensions["errors"] = errors;

        if (status == StatusCodes.Status500InternalServerError)
        {
            var traceId = httpContext.TraceIdentifier;
            problem.Extensions["traceId"] = traceId;

            await errorLogWriter.WriteAsync(
                BuildEntry(httpContext, exception, traceId), CancellationToken.None);
        }

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }

    private ErrorLogEntry BuildEntry(HttpContext httpContext, Exception exception, string traceId)
    {
        var request = httpContext.Request;
        var principal = httpContext.User;
        var postgres = FindPostgresException(exception);

        return new ErrorLogEntry
        {
            TraceId = Truncate(traceId, 100)!,
            StatusCode = StatusCodes.Status500InternalServerError,
            ExceptionType = Truncate(exception.GetType().FullName ?? exception.GetType().Name, 500)!,
            Message = exception.Message,
            InnerExceptions = JoinInnerMessages(exception),
            StackTrace = exception.ToString(),

            DatabaseSqlState = Truncate(postgres?.SqlState, 50),
            DatabaseConstraintName = Truncate(postgres?.ConstraintName, 500),
            DatabaseTableName = Truncate(postgres?.TableName, 500),
            DatabaseColumnName = Truncate(postgres?.ColumnName, 500),
            DatabaseDetail = postgres?.Detail,

            HttpMethod = Truncate(request.Method, 16),
            Path = Truncate(request.Path.Value, 2000),
            QueryString = Truncate(request.QueryString.Value, 2000),
            EndpointName = Truncate(httpContext.GetEndpoint()?.DisplayName, 500),
            RequestBody = httpContext.Items[RequestBodyBufferingMiddleware.ItemKey] as string,

            UserId = ParseGuid(principal.FindFirstValue(ClaimTypes.NameIdentifier)),
            UserName = Truncate(
                principal.FindFirstValue(ClaimTypes.Name) ??
                principal.FindFirstValue(AppClaims.UserName), 256),
            Roles = Truncate(JoinRoles(principal), 500),
            FacilityId = ParseGuid(principal.FindFirstValue(AppClaims.FacilityId)),
            OrganizationId = ParseGuid(principal.FindFirstValue(AppClaims.OrganizationId)),

            IpAddress = Truncate(httpContext.Connection.RemoteIpAddress?.ToString(), 100),
            UserAgent = Truncate(request.Headers.UserAgent.ToString(), 1000),
            EnvironmentName = Truncate(environment.EnvironmentName, 100),
            MachineName = Truncate(System.Environment.MachineName, 200)
        };
    }

    private static string? JoinInnerMessages(Exception exception)
    {
        var messages = new List<string>();
        for (var inner = exception.InnerException; inner is not null; inner = inner.InnerException)
            messages.Add(inner.Message);

        return messages.Count == 0 ? null : string.Join(" | ", messages);
    }

    private static PostgresException? FindPostgresException(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is PostgresException postgres)
                return postgres;
        }

        return null;
    }

    private static string? JoinRoles(ClaimsPrincipal principal)
    {
        var roles = principal.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Distinct()
            .ToArray();

        return roles.Length == 0 ? null : string.Join(",", roles);
    }

    private static Guid? ParseGuid(string? value) =>
        Guid.TryParse(value, out var id) ? id : null;

    private static string? Truncate(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];
}
