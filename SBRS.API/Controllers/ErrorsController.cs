using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ErrorLogs.DTOs;
using SBRS.Application.Features.ErrorLogs.Queries;
using SBRS.Authorization;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Policies.SystemAdminOnly)]
public class ErrorsController(ISender sender) : ControllerBase
{
    [HttpGet("GetAll")]
    public async Task<ActionResult<PagedResult<ErrorLogListItemDto>>> GetAll(
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] Guid? userId = null,
        [FromQuery] Guid? facilityId = null,
        [FromQuery] int? statusCode = null,
        [FromQuery] string? traceId = null,
        [FromQuery] string? path = null,
        [FromQuery] int page = 1,
        CancellationToken ct = default) =>
        Ok(await sender.Send(
            new GetAllErrorLogsQuery(page, from, to, userId, facilityId, statusCode, traceId, path),
            ct));

    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<ErrorLogDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetErrorLogByIdQuery(id), ct));

    [HttpGet("GetByTraceId/{traceId}")]
    public async Task<ActionResult<ErrorLogDto>> GetByTraceId(string traceId, CancellationToken ct) =>
        Ok(await sender.Send(new GetErrorLogByTraceIdQuery(traceId), ct));
}
