using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Application.Features.Sectors.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sectors.Queries;

public sealed record GetSectorsByFacilityCategoryQuery(Guid FacilityCategoryId, bool? IsActive)
    : IRequest<IReadOnlyList<SectorDto>>;

public sealed class GetSectorsByFacilityCategoryQueryValidator
    : AbstractValidator<GetSectorsByFacilityCategoryQuery>
{
    public GetSectorsByFacilityCategoryQueryValidator()
    {
        RuleFor(x => x.FacilityCategoryId).NotEmpty();
    }
}

public sealed class GetSectorsByFacilityCategoryQueryHandler(ISectorRepository sectors)
    : IRequestHandler<GetSectorsByFacilityCategoryQuery, IReadOnlyList<SectorDto>>
{
    public async Task<IReadOnlyList<SectorDto>> Handle(
        GetSectorsByFacilityCategoryQuery q, CancellationToken ct)
    {
        if (!await sectors.FacilityCategoryExistsAsync(q.FacilityCategoryId, ct))
            throw new NotFoundException(nameof(FacilityCategoryEntity), q.FacilityCategoryId);

        // same repository query as GetAll: only the mandatory category filter and the optional active flag
        return (await sectors.GetAllAsync(q.FacilityCategoryId, q.IsActive, null, ct))
            .Select(s => s.ToDto())
            .ToList();
    }
}
