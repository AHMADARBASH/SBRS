using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.FacilityCapabilities.DTOs;
using SBRS.Application.Features.FacilityCapabilities.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.FacilityCapabilities.Queries;

public sealed record GetFacilityCapabilityByIdQuery(Guid Id) : IRequest<FacilityCapabilityDto>;

public sealed class GetFacilityCapabilityByIdQueryHandler(IFacilityCapabilityRepository capabilities)
    : IRequestHandler<GetFacilityCapabilityByIdQuery, FacilityCapabilityDto>
{
    public async Task<FacilityCapabilityDto> Handle(GetFacilityCapabilityByIdQuery q, CancellationToken ct)
    {
        var entity = await capabilities.GetByIdAsync(q.Id, ct)
                     ?? throw new NotFoundException(nameof(FacilityCapabilityEntity), q.Id);

        return entity.ToDto();
    }
}
