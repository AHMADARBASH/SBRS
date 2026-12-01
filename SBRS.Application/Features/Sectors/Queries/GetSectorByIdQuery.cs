using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Application.Features.Sectors.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sectors.Queries;

public sealed record GetSectorByIdQuery(Guid Id) : IRequest<SectorDto>;

public sealed class GetSectorByIdQueryHandler(ISectorRepository sectors)
    : IRequestHandler<GetSectorByIdQuery, SectorDto>
{
    public async Task<SectorDto> Handle(GetSectorByIdQuery q, CancellationToken ct)
    {
        var sector = await sectors.GetByIdAsync(q.Id, ct)
                     ?? throw new NotFoundException(nameof(SectorEntity), q.Id);

        return sector.ToDto();
    }
}
