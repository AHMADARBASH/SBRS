using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.MedicalServiceCategories.DTOs;
using SBRS.Application.Features.MedicalServiceCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServiceCategories.Queries;

public sealed record GetMedicalServiceCategoryByIdQuery(Guid Id) : IRequest<MedicalServiceCategoryDto>;

public sealed class GetMedicalServiceCategoryByIdQueryHandler(IMedicalServiceCategoryRepository categories)
    : IRequestHandler<GetMedicalServiceCategoryByIdQuery, MedicalServiceCategoryDto>
{
    public async Task<MedicalServiceCategoryDto> Handle(
        GetMedicalServiceCategoryByIdQuery q, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(q.Id, ct)
                       ?? throw new NotFoundException(nameof(MedicalServiceCategoryEntity), q.Id);

        return category.ToDto();
    }
}
