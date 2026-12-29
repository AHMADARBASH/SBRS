using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.XRays.DTOs;
using SBRS.Application.Features.XRays.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.XRays.Queries;

public sealed record GetXRayByIdQuery(Guid Id) : IRequest<XRayDto>;

public sealed class GetXRayByIdQueryHandler(IXRayRepository xRays)
    : IRequestHandler<GetXRayByIdQuery, XRayDto>
{
    public async Task<XRayDto> Handle(GetXRayByIdQuery q, CancellationToken ct)
    {
        var entity = await xRays.GetByIdAsync(q.Id, ct)
                     ?? throw new NotFoundException(nameof(XRayEntity), q.Id);

        return entity.ToDto();
    }
}
