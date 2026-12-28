using MediatR;
using SBRS.Application.Features.MedicalServiceCategories.DTOs;
using SBRS.Application.Features.MedicalServiceCategories.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServiceCategories.Queries;

public sealed record GetMedicalServiceCategoriesQuery : IRequest<IReadOnlyList<MedicalServiceCategoryDto>>;

public sealed class GetMedicalServiceCategoriesQueryHandler(IMedicalServiceCategoryRepository categories)
    : IRequestHandler<GetMedicalServiceCategoriesQuery, IReadOnlyList<MedicalServiceCategoryDto>>
{
    public async Task<IReadOnlyList<MedicalServiceCategoryDto>> Handle(
        GetMedicalServiceCategoriesQuery q, CancellationToken ct) =>
        (await categories.GetAllAsync(ct)).Select(c => c.ToDto()).ToList();
}
