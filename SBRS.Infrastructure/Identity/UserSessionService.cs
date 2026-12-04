using Microsoft.EntityFrameworkCore;
using SBRS.Application.Common.DTOs;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.Auth.DTOs;
using SBRS.Application.Features.Facilities.Mappings;
using SBRS.Domain.Constants;
using SBRS.Domain.Entities;
using SBRS.Infrastructure.Persistence;

namespace SBRS.Infrastructure.Identity;

/// <summary>
/// Composes the session payload returned by Me, Login and Refresh. The scope is taken from the
/// user's own record (OrganizationId/BranchId/FacilityId), not from the request principal, so the
/// same result is produced before authentication (Login) and after it (Me).
/// </summary>
public class UserSessionService(AppDbContext db) : IUserSessionService
{
    public async Task<CurrentUserDto> BuildAsync(AuthenticatedUser user, CancellationToken ct = default)
    {
        // One query for the whole facility graph (same navigations as the facilities endpoints).
        // Roles without a facility keep Facility = null.
        FacilityEntity? facilityEntity = null;
        if (user.FacilityId is { } facilityId)
        {
            facilityEntity = await db.Facilities.AsNoTracking().AsSplitQuery()
                .Include(f => f.Branch)
                .Include(f => f.Area)
                .Include(f => f.FacilityType)
                .Include(f => f.FacilityCategory)
                    .ThenInclude(c => c.Sector)
                .Include(f => f.FacilityCategory)
                    .ThenInclude(c => c.Capabilities.Where(l => l.IsActive))
                        .ThenInclude(l => l.FacilityCapability)
                .FirstOrDefaultAsync(f => f.Id == facilityId, ct);
        }

        // OrganizationAdmin: their own organization. Facility roles fall back to the
        // organization of the facility's branch.
        var organizationId = user.OrganizationId ?? facilityEntity?.Branch.organizationId;
        var organization = organizationId is { } id
            ? MapOrganization(await db.Organizations.AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id, ct))
            : null;

        return new CurrentUserDto(
            user.Id, user.UserName, user.FirstName, user.LastName, user.Role,
            user.Role == Roles.SystemAdmin, user.IsMobile,
            user.OrganizationId, user.BranchId, user.FacilityId,
            organization, facilityEntity?.ToDto());
    }

    private static OrganizationSummaryDto? MapOrganization(OrganizationEntity? organization) =>
        organization is null
            ? null
            : new OrganizationSummaryDto(
                organization.Id, organization.Code, organization.ArName, organization.EnName, organization.IsActive);
}
