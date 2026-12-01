using FluentValidation;
using MediatR;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ActivityCategories.DTOs;
using SBRS.Application.Features.ActivityCategories.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityCategories.Queries;

public sealed record GetActivityCategoriesQuery(
    Guid? FacilityCategoryId, bool? IsActive, bool? IsOneDay, string? Search, int Page)
    : IRequest<PagedResult<ActivityCategoryDto>>;

public sealed class GetActivityCategoriesQueryValidator : AbstractValidator<GetActivityCategoriesQuery>
{
    public GetActivityCategoriesQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
        RuleFor(x => x.Search).MaximumLength(200);
    }
}

public sealed class GetActivityCategoriesQueryHandler(IActivityCategoryRepository activityCategories)
    : IRequestHandler<GetActivityCategoriesQuery, PagedResult<ActivityCategoryDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<ActivityCategoryDto>> Handle(GetActivityCategoriesQuery q, CancellationToken ct)
    {
        var (items, totalCount) = await activityCategories.GetPagedAsync(
            q.FacilityCategoryId, q.IsActive, q.IsOneDay, q.Search, q.Page, PageSize, ct);

        return new PagedResult<ActivityCategoryDto>(
            items.Select(a => a.ToDto()).ToList(), q.Page, PageSize, totalCount);
    }
}
