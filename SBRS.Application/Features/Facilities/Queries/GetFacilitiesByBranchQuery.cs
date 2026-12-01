using MediatR;
using SBRS.Application.Features.Facilities.DTOs;
using SBRS.Application.Features.Facilities.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Facilities.Queries;

public record GetFacilitiesByBranchQuery(
    Guid BranchId, bool IncludeInactive = false, Guid? FacilityCategoryId = null, Guid? SectorId = null)
    : IRequest<List<FacilityDto>>;

public class GetFacilitiesByBranchQueryHandler(IFacilityRepository facilities)
    : IRequestHandler<GetFacilitiesByBranchQuery, List<FacilityDto>>
{
    public async Task<List<FacilityDto>> Handle(GetFacilitiesByBranchQuery request, CancellationToken ct)
    {
        var items = await facilities.GetByBranchAsync(
            request.BranchId, request.IncludeInactive, request.FacilityCategoryId, request.SectorId, ct);
        return items.Select(f => f.ToDto()).ToList();
    }
}
