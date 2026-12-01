using FluentValidation;
using MediatR;
using SBRS.Application.Features.FacilityCategories.DTOs;
using SBRS.Application.Features.FacilityCategories.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.FacilityCategories.Queries;

public sealed record GetFacilityCategoriesQuery(Guid? SectorId, bool? IsActive, string? Search)
    : IRequest<IReadOnlyList<FacilityCategoryDto>>;

public sealed class GetFacilityCategoriesQueryValidator : AbstractValidator<GetFacilityCategoriesQuery>
{
    public GetFacilityCategoriesQueryValidator()
    {
        RuleFor(x => x.Search).MaximumLength(200);
    }
}

public sealed class GetFacilityCategoriesQueryHandler(IFacilityCategoryRepository facilityCategories)
    : IRequestHandler<GetFacilityCategoriesQuery, IReadOnlyList<FacilityCategoryDto>>
{
    public async Task<IReadOnlyList<FacilityCategoryDto>> Handle(GetFacilityCategoriesQuery q, CancellationToken ct) =>
        (await facilityCategories.GetAllAsync(q.SectorId, q.IsActive, q.Search, ct))
            .Select(c => c.ToDto())
            .ToList();
}
