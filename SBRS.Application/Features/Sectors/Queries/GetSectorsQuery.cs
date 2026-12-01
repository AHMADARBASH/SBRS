using FluentValidation;
using MediatR;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Application.Features.Sectors.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sectors.Queries;

public sealed record GetSectorsQuery : IRequest<IReadOnlyList<SectorDto>>;

public sealed class GetSectorsQueryHandler(ISectorRepository sectors)
    : IRequestHandler<GetSectorsQuery, IReadOnlyList<SectorDto>>
{
    public async Task<IReadOnlyList<SectorDto>> Handle(GetSectorsQuery q, CancellationToken ct) =>
        (await sectors.GetAllAsync(ct)).Select(s => s.ToDto()).ToList();
}
