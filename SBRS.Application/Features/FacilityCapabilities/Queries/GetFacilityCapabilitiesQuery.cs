using MediatR;
using SBRS.Application.Features.FacilityCapabilities.DTOs;
using SBRS.Application.Features.FacilityCapabilities.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.FacilityCapabilities.Queries;

public sealed record GetFacilityCapabilitiesQuery : IRequest<IReadOnlyList<FacilityCapabilityDto>>;

public sealed class GetFacilityCapabilitiesQueryHandler(IFacilityCapabilityRepository capabilities)
    : IRequestHandler<GetFacilityCapabilitiesQuery, IReadOnlyList<FacilityCapabilityDto>>
{
    public async Task<IReadOnlyList<FacilityCapabilityDto>> Handle(
        GetFacilityCapabilitiesQuery q, CancellationToken ct) =>
        (await capabilities.GetAllAsync(ct)).Select(c => c.ToDto()).ToList();
}
