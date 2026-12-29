using MediatR;
using SBRS.Application.Features.XRays.DTOs;
using SBRS.Application.Features.XRays.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.XRays.Queries;

public sealed record GetXRaysQuery : IRequest<IReadOnlyList<XRayDto>>;

public sealed class GetXRaysQueryHandler(IXRayRepository xRays)
    : IRequestHandler<GetXRaysQuery, IReadOnlyList<XRayDto>>
{
    public async Task<IReadOnlyList<XRayDto>> Handle(GetXRaysQuery q, CancellationToken ct) =>
        (await xRays.GetAllAsync(ct)).Select(x => x.ToDto()).ToList();
}
