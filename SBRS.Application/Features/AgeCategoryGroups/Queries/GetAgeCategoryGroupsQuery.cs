using MediatR;
using SBRS.Application.Features.AgeCategoryGroups.DTOs;
using SBRS.Application.Features.AgeCategoryGroups.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategoryGroups.Queries;

public sealed record GetAgeCategoryGroupsQuery(bool IncludeInactive)
    : IRequest<IReadOnlyList<AgeCategoryGroupDto>>;

public sealed class GetAgeCategoryGroupsQueryHandler(IAgeCategoryGroupRepository groups)
    : IRequestHandler<GetAgeCategoryGroupsQuery, IReadOnlyList<AgeCategoryGroupDto>>
{
    public async Task<IReadOnlyList<AgeCategoryGroupDto>> Handle(
        GetAgeCategoryGroupsQuery q, CancellationToken ct) =>
        (await groups.GetAllAsync(q.IncludeInactive, ct)).Select(g => g.ToDto()).ToList();
}
