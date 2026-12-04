using FluentValidation;
using MediatR;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ErrorLogs.DTOs;
using SBRS.Application.Features.ErrorLogs.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ErrorLogs.Queries;

public sealed record GetAllErrorLogsQuery(
    int Page = 1,
    DateTime? From = null,
    DateTime? To = null,
    Guid? UserId = null,
    Guid? FacilityId = null,
    int? StatusCode = null,
    string? TraceId = null,
    string? Path = null) : IRequest<PagedResult<ErrorLogListItemDto>>;

public sealed class GetAllErrorLogsQueryValidator : AbstractValidator<GetAllErrorLogsQuery>
{
    public GetAllErrorLogsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.StatusCode)
            .InclusiveBetween(100, 599)
            .When(x => x.StatusCode.HasValue);
        RuleFor(x => x.TraceId).MaximumLength(100);
        RuleFor(x => x.Path).MaximumLength(2000);
    }
}

public sealed class GetAllErrorLogsQueryHandler(IErrorLogRepository errorLogs)
    : IRequestHandler<GetAllErrorLogsQuery, PagedResult<ErrorLogListItemDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<ErrorLogListItemDto>> Handle(
        GetAllErrorLogsQuery q, CancellationToken ct)
    {
        var (items, totalCount) = await errorLogs.GetPagedAsync(
            q.From, q.To, q.UserId, q.FacilityId, q.StatusCode, q.TraceId, q.Path,
            q.Page, PageSize, ct);

        return new PagedResult<ErrorLogListItemDto>(
            items.Select(e => e.ToListItemDto()).ToList(), q.Page, PageSize, totalCount);
    }
}
