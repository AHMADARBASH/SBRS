using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.AgeCategories.DTOs;
using SBRS.Application.Features.AgeCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategories.Queries;

public sealed record GetAgeCategoryByIdQuery(Guid Id) : IRequest<AgeCategoryDto>;

public sealed class GetAgeCategoryByIdQueryValidator : AbstractValidator<GetAgeCategoryByIdQuery>
{
    public GetAgeCategoryByIdQueryValidator() => RuleFor(x => x.Id).NotEmpty();
}

public sealed class GetAgeCategoryByIdQueryHandler(IAgeCategoryRepository categories)
    : IRequestHandler<GetAgeCategoryByIdQuery, AgeCategoryDto>
{
    public async Task<AgeCategoryDto> Handle(GetAgeCategoryByIdQuery q, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(q.Id, ct)
                       ?? throw new NotFoundException(nameof(AgeCategoryEntity), q.Id);

        return category.ToDto();
    }
}
