using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Application.Features.ActivityLogSubscribers.Mappings;
using SBRS.Application.Features.Beneficiaries.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSubscribers;

// Builds the nested beneficiary DTO the same way the facility beneficiary GetAll does:
// identities and the full area chain are loaded in one query each for the whole page.
internal static class ActivityLogSubscriberDtoBuilder
{
    public static async Task<IReadOnlyList<ActivityLogSubscriberDto>> BuildAsync(
        IReadOnlyList<ActivityLogSubscriberEntity> activityLogSubscribers,
        IBeneficiaryIdentityRepository identities,
        IGeographyRepository geography,
        CancellationToken ct)
    {
        var beneficiaryIds = activityLogSubscribers
            .Select(s => s.BeneficiaryId).Distinct().ToList();
        var areaIds = activityLogSubscribers
            .Select(s => s.Beneficiary.AreaId).Distinct().ToList();

        var identityMap = await identities.GetByBeneficiaryIdsAsync(beneficiaryIds, ct);
        var areaMap = await geography.GetAreaChainsAsync(areaIds, ct);

        return activityLogSubscribers.Select(s => s.ToDto(
                s.Beneficiary.ToListItemDto(
                    identityMap.TryGetValue(s.BeneficiaryId, out var list) ? list : [],
                    areaMap.TryGetValue(s.Beneficiary.AreaId, out var area) ? area : null)))
            .ToList();
    }
}
