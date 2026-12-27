using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Groups.DTOs;
using SBRS.Application.Features.Groups.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Groups.Queries;

public sealed record GetGroupByBeneficiaryQuery(Guid BeneficiaryId, Guid FacilityId)
    : IRequest<GroupDto>;

public sealed class GetGroupByBeneficiaryQueryValidator : AbstractValidator<GetGroupByBeneficiaryQuery>
{
    public GetGroupByBeneficiaryQueryValidator()
    {
        RuleFor(x => x.BeneficiaryId).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetGroupByBeneficiaryQueryHandler(IGroupRepository groups)
    : IRequestHandler<GetGroupByBeneficiaryQuery, GroupDto>
{
    public async Task<GroupDto> Handle(GetGroupByBeneficiaryQuery q, CancellationToken ct)
    {
        var group = await groups.GetByBeneficiaryAndFacilityAsync(q.BeneficiaryId, q.FacilityId, ct)
                    ?? throw new NotFoundException(nameof(GroupEntity), q.BeneficiaryId);
        var counts = await groups.GetMemberCountsAsync([group.Id], ct);

        return group.ToDto(counts.GetValueOrDefault(group.Id));
    }
}
