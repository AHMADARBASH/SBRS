using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Interfaces;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Activities;

internal static class ActivityScope
{
    /// <summary>
    /// Resolves the sector of the current user's facility on the server. Returns null when the user
    /// has no facility scope (system and organization level roles), meaning no sector restriction.
    /// </summary>
    public static async Task<Guid?> ResolveSectorIdAsync(
        ICurrentUser currentUser, IFacilityRepository facilities, CancellationToken ct)
    {
        if (currentUser.FacilityId is not { } facilityId)
            return null;

        var facility = await facilities.GetByIdWithDetailsAsync(facilityId, ct)
                       ?? throw new ForbiddenException("No facility is assigned to this user.");

        return facility.FacilityCategory.SectorId;
    }
}
