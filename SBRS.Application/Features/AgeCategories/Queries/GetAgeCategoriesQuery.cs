using MediatR;
using SBRS.Application.Features.AgeCategories.DTOs;
using SBRS.Application.Features.AgeCategories.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategories.Queries;

public sealed record GetAgeCategoriesQuery() : IRequest<IReadOnlyList<AgeCategoryDto>>;

public sealed class GetAgeCategoriesQueryHandler(IAgeCategoryRepository categories)
    : IRequestHandler<GetAgeCategoriesQuery, IReadOnlyList<AgeCategoryDto>>
{
    public async Task<IReadOnlyList<AgeCategoryDto>> Handle(
        GetAgeCategoriesQuery q, CancellationToken ct) =>
        (await categories.GetAllAsync(ct)).Select(c => c.ToDto()).ToList();
}
