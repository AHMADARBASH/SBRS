using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Groups.DTOs;
using SBRS.Application.Features.Groups.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Groups.Queries;

public sealed record GetGroupByIdQuery(Guid Id, Guid FacilityId) : IRequest<GroupDto>;

public sealed class GetGroupByIdQueryValidator : AbstractValidator<GetGroupByIdQuery>
{
    public GetGroupByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetGroupByIdQueryHandler(IGroupRepository groups)
    : IRequestHandler<GetGroupByIdQuery, GroupDto>
{
    public async Task<GroupDto> Handle(GetGroupByIdQuery q, CancellationToken ct)
    {
        var group = await groups.GetByIdWithDetailsAsync(q.Id, q.FacilityId, ct)
                    ?? throw new NotFoundException(nameof(GroupEntity), q.Id);
        var counts = await groups.GetMemberCountsAsync([group.Id], ct);

        return group.ToDto(counts.GetValueOrDefault(group.Id));
    }
}
