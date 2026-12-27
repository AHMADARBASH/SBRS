using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.Beneficiaries.DTOs;
using SBRS.Application.Features.Beneficiaries.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Groups.Queries;

public sealed record GetGroupBeneficiariesQuery(Guid GroupId, Guid FacilityId, int Page)
    : IRequest<PagedResult<BeneficiaryListItemDto>>;

public sealed class GetGroupBeneficiariesQueryValidator : AbstractValidator<GetGroupBeneficiariesQuery>
{
    public GetGroupBeneficiariesQueryValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
    }
}

public sealed class GetGroupBeneficiariesQueryHandler(
    IGroupRepository groups,
    IBeneficiaryGroupRepository memberships,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography)
    : IRequestHandler<GetGroupBeneficiariesQuery, PagedResult<BeneficiaryListItemDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<BeneficiaryListItemDto>> Handle(
        GetGroupBeneficiariesQuery q, CancellationToken ct)
    {
        // The group must belong to this facility, otherwise 404.
        _ = await groups.GetByIdWithDetailsAsync(q.GroupId, q.FacilityId, ct)
            ?? throw new NotFoundException(nameof(GroupEntity), q.GroupId);

        var (items, totalCount) = await memberships.GetPagedByGroupAsync(
            q.GroupId, q.FacilityId, q.Page, PageSize, ct);

        // Two batch queries for the whole page, same DTO as Beneficiaries GetAll.
        var identityMap = await identities.GetByBeneficiaryIdsAsync(
            items.Select(b => b.Id).ToList(), ct);
        var areaMap = await geography.GetAreaChainsAsync(
            items.Select(b => b.AreaId).ToList(), ct);

        return new PagedResult<BeneficiaryListItemDto>(
            items.Select(b => b.ToListItemDto(
                identityMap.TryGetValue(b.Id, out var list) ? list : [],
                areaMap.TryGetValue(b.AreaId, out var area) ? area : null)).ToList(),
            q.Page, PageSize, totalCount);
    }
}
