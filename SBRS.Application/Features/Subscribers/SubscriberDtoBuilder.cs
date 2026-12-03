using SBRS.Application.Features.Beneficiaries.Mappings;
using SBRS.Application.Features.Subscribers.DTOs;
using SBRS.Application.Features.Subscribers.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Subscribers;

// Builds the nested beneficiary DTO the same way the facility beneficiary GetAll does:
// identities and the full area chain are loaded in one query each for the whole page.
internal static class SubscriberDtoBuilder
{
    public static async Task<IReadOnlyList<SubscriberDto>> BuildAsync(
        IReadOnlyList<SubscriberEntity> subscribers,
        IBeneficiaryIdentityRepository identities,
        IGeographyRepository geography,
        CancellationToken ct)
    {
        var beneficiaryIds = subscribers.Select(s => s.BeneficiaryId).Distinct().ToList();
        var areaIds = subscribers.Select(s => s.Beneficiary.AreaId).Distinct().ToList();

        var identityMap = await identities.GetByBeneficiaryIdsAsync(beneficiaryIds, ct);
        var areaMap = await geography.GetAreaChainsAsync(areaIds, ct);

        return subscribers.Select(s => s.ToDto(
                s.Beneficiary.ToListItemDto(
                    identityMap.TryGetValue(s.BeneficiaryId, out var list) ? list : [],
                    areaMap.TryGetValue(s.Beneficiary.AreaId, out var area) ? area : null)))
            .ToList();
    }
}
