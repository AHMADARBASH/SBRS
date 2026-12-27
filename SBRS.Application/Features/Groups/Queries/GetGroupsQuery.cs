using FluentValidation;
using MediatR;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.Groups.DTOs;
using SBRS.Application.Features.Groups.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Groups.Queries;

public sealed record GetGroupsQuery(Guid FacilityId, int Page)
    : IRequest<PagedResult<GroupDto>>;

public sealed class GetGroupsQueryValidator : AbstractValidator<GetGroupsQuery>
{
    public GetGroupsQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
    }
}

public sealed class GetGroupsQueryHandler(IGroupRepository groups)
    : IRequestHandler<GetGroupsQuery, PagedResult<GroupDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<GroupDto>> Handle(GetGroupsQuery q, CancellationToken ct)
    {
        var (items, totalCount) = await groups.GetPagedAsync(q.FacilityId, q.Page, PageSize, ct);
        var counts = await groups.GetMemberCountsAsync(items.Select(g => g.Id).ToList(), ct);

        return new PagedResult<GroupDto>(
            items.Select(g => g.ToDto(counts.GetValueOrDefault(g.Id))).ToList(),
            q.Page, PageSize, totalCount);
    }
}
