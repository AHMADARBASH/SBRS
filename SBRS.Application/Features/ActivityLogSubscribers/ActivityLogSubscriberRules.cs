using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Visits;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSubscribers;

// Participant rules shared by the Add Subscriber endpoint and AddActivityLogCommand.
// Validate and stage entities without saving; the handler calls SaveChangesAsync once.
internal static class ActivityLogSubscriberRules
{
    // same eligibility rule as visits: exists, active, not merged away, enrolled at the facility
    public static Task<BeneficiaryEntity> EnsureEligibleAsync(
        Guid beneficiaryId, Guid facilityId,
        IBeneficiaryRepository beneficiaries, IFacilityBeneficiaryRepository enrollments,
        CancellationToken ct) =>
        VisitRules.GetEligibleBeneficiaryAsync(beneficiaryId, facilityId, beneficiaries, enrollments, ct);

    public static async Task EnsureNotAlreadySubscribedAsync(
        Guid beneficiaryId, Guid activityLogId,
        IActivityLogSubscriberRepository subscribers, CancellationToken ct)
    {
        if (await subscribers.ExistsAsync(beneficiaryId, activityLogId, ct))
            throw new ConflictException("A beneficiary is already subscribed to this activity log.");
    }

    public static ActivityLogSubscriberEntity Stage(Guid beneficiaryId, Guid activityLogId) =>
        new(beneficiaryId, activityLogId);
}
