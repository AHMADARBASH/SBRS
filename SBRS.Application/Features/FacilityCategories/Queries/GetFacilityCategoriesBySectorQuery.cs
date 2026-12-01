using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.FacilityCategories.DTOs;
using SBRS.Application.Features.FacilityCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.FacilityCategories.Queries;

public sealed record GetFacilityCategoriesBySectorQuery(Guid SectorId, bool? IsActive)
    : IRequest<IReadOnlyList<FacilityCategoryDto>>;

public sealed class GetFacilityCategoriesBySectorQueryValidator
    : AbstractValidator<GetFacilityCategoriesBySectorQuery>
{
    public GetFacilityCategoriesBySectorQueryValidator()
    {
        RuleFor(x => x.SectorId).NotEmpty();
    }
}

public sealed class GetFacilityCategoriesBySectorQueryHandler(IFacilityCategoryRepository facilityCategories)
    : IRequestHandler<GetFacilityCategoriesBySectorQuery, IReadOnlyList<FacilityCategoryDto>>
{
    public async Task<IReadOnlyList<FacilityCategoryDto>> Handle(
        GetFacilityCategoriesBySectorQuery q, CancellationToken ct)
    {
        if (!await facilityCategories.SectorExistsAsync(q.SectorId, ct))
            throw new NotFoundException(nameof(SectorEntity), q.SectorId);

        // same repository query as GetAll: only the mandatory sector filter and the optional active flag
        return (await facilityCategories.GetAllAsync(q.SectorId, q.IsActive, null, ct))
            .Select(c => c.ToDto())
            .ToList();
    }
}
