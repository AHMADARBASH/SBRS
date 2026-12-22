using FluentValidation;
using MediatR;
using SBRS.Application.Features.AgeCategories.DTOs;
using SBRS.Application.Features.AgeCategories.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategories.Queries;

public sealed record GetAgeCategoriesByGroupIdQuery(Guid AgeCategoryGroupId)
    : IRequest<IReadOnlyList<AgeCategoryDto>>;

public sealed class GetAgeCategoriesByGroupIdQueryValidator
    : AbstractValidator<GetAgeCategoriesByGroupIdQuery>
{
    public GetAgeCategoriesByGroupIdQueryValidator() =>
        RuleFor(x => x.AgeCategoryGroupId).NotEmpty();
}

public sealed class GetAgeCategoriesByGroupIdQueryHandler(IAgeCategoryRepository categories)
    : IRequestHandler<GetAgeCategoriesByGroupIdQuery, IReadOnlyList<AgeCategoryDto>>
{
    public async Task<IReadOnlyList<AgeCategoryDto>> Handle(
        GetAgeCategoriesByGroupIdQuery q, CancellationToken ct) =>
        (await categories.GetByGroupIdAsync(q.AgeCategoryGroupId, ct))
            .Select(c => c.ToDto()).ToList();
}
