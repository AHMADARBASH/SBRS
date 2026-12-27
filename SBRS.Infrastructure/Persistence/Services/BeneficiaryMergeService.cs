using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Interfaces;
using SBRS.Domain.Entities;
using SBRS.Domain.Enums;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Services;

public sealed class BeneficiaryMergeService(
    AppDbContext db,
    IUnitOfWork unitOfWork,
    ILogger<BeneficiaryMergeService> logger) : IBeneficiaryMergeService
{
    public async Task MergeAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy, CancellationToken ct)
    {
        if (duplicateId == survivorId)
            throw new DomainException("A beneficiary cannot be merged into itself.");

        await unitOfWork.BeginTransactionAsync(ct);
        try
        {
            // Bulk operations bypass the change tracker; nothing loaded before them may be saved.
            db.ChangeTracker.Clear();

            await LockBeneficiariesAsync(duplicateId, survivorId, ct);

            var duplicate = await db.Beneficiaries.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == duplicateId, ct)
                ?? throw new NotFoundException(nameof(BeneficiaryEntity), duplicateId);
            var survivor = await db.Beneficiaries.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == survivorId, ct)
                ?? throw new NotFoundException(nameof(BeneficiaryEntity), survivorId);

            if (duplicate.MergedIntoBeneficiaryId is not null ||
                duplicate.MatchReviewStatus == BeneficiaryMatchReviewStatus.MergedIntoExisting)
                throw new ConflictException("The duplicate beneficiary is already merged.");
            if (survivor.MergedIntoBeneficiaryId is not null ||
                survivor.MatchReviewStatus == BeneficiaryMatchReviewStatus.MergedIntoExisting)
                throw new ConflictException("The survivor beneficiary is merged away.");
            if (duplicate.MatchReviewStatus != BeneficiaryMatchReviewStatus.PendingReview)
                throw new DomainException("This beneficiary has no pending match review.");

            var now = DateTime.UtcNow;

            await RepointEarlierMergesAsync(duplicateId, survivorId, reviewedBy, now, ct);
            await SetEarlierEnrollmentDateAsync(survivorId, duplicate.EnrollmentDate, reviewedBy, now, ct);
            await MoveVisitsAsync(duplicateId, survivorId, reviewedBy, now, ct);
            await MoveEnrollmentsAsync(duplicateId, survivorId, reviewedBy, now, ct);
            await MoveGroupMembershipsAsync(duplicateId, survivorId, reviewedBy, now, ct);
            await MoveIdentitiesAsync(duplicateId, survivorId, reviewedBy, now, ct);
            await MoveDisabilitiesAsync(duplicateId, survivorId, reviewedBy, now, ct);
            await MoveChronicDiseasesAsync(duplicateId, survivorId, reviewedBy, now, ct);
            await MergeSubscriptionsAsync(duplicateId, survivorId, reviewedBy, now, ct);
            await MergeProfilesAsync(duplicateId, survivorId, reviewedBy, now, ct);

            var trackedDuplicate = await db.Beneficiaries.FirstAsync(x => x.Id == duplicateId, ct);
            trackedDuplicate.MergeInto(survivorId, reviewedBy);
            db.Entry(trackedDuplicate).Property(x => x.UpdatedBy).CurrentValue = reviewedBy;

            await unitOfWork.SaveChangesAsync(ct);
            await unitOfWork.CommitAsync(ct);
        }
        catch (Exception ex)
        {
            try
            {
                await unitOfWork.RollbackAsync(ct);
            }
            catch
            {
                // keep the original failure; a failed rollback must not mask it
            }

            if (IsMergeConflict(ex))
                throw new ConflictException(
                    "The beneficiaries were changed by another operation, retry.");

            throw;
        }
    }

    private async Task LockBeneficiariesAsync(Guid firstId, Guid secondId, CancellationToken ct)
    {
        // Always lock in ascending id order so two concurrent merges cannot deadlock.
        var (first, second) = firstId.CompareTo(secondId) <= 0
            ? (firstId, secondId)
            : (secondId, firstId);

        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT 1 FROM beneficiaries WHERE id = {first} FOR UPDATE", ct);
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT 1 FROM beneficiaries WHERE id = {second} FOR UPDATE", ct);
    }

    private Task RepointEarlierMergesAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy,
        DateTime now, CancellationToken ct) =>
        db.Beneficiaries.IgnoreQueryFilters()
            .Where(x => x.MergedIntoBeneficiaryId == duplicateId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.MergedIntoBeneficiaryId, survivorId)
                .SetProperty(x => x.UpdatedAt, now)
                .SetProperty(x => x.UpdatedBy, reviewedBy), ct);

    private Task SetEarlierEnrollmentDateAsync(Guid survivorId, DateOnly duplicateEnrollmentDate,
        Guid reviewedBy, DateTime now, CancellationToken ct) =>
        db.Beneficiaries.IgnoreQueryFilters()
            .Where(x => x.Id == survivorId && x.EnrollmentDate > duplicateEnrollmentDate)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.EnrollmentDate, duplicateEnrollmentDate)
                .SetProperty(x => x.UpdatedAt, now)
                .SetProperty(x => x.UpdatedBy, reviewedBy), ct);

    private async Task MoveVisitsAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy,
        DateTime now, CancellationToken ct)
    {
        var duplicateVisits = db.Visits.IgnoreQueryFilters()
            .Where(v => v.BeneficiaryId == duplicateId);
        var survivorVisits = db.Visits.IgnoreQueryFilters()
            .Where(v => v.BeneficiaryId == survivorId);

        var skipped = await duplicateVisits
            .Where(v => v.IsActive && survivorVisits.Any(s =>
                s.IsActive && s.FacilityId == v.FacilityId && s.VisitDate == v.VisitDate))
            .Select(v => new { v.Id, v.FacilityId, v.VisitDate })
            .ToListAsync(ct);

        foreach (var visit in skipped)
            logger.LogWarning(
                "Beneficiary merge skipped duplicate visit {VisitId} at facility {FacilityId} on {VisitDate}: the survivor already has an active visit.",
                visit.Id, visit.FacilityId, visit.VisitDate);

        await duplicateVisits
            .Where(v => !v.IsActive || !survivorVisits.Any(s =>
                s.IsActive && s.FacilityId == v.FacilityId && s.VisitDate == v.VisitDate))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(v => v.BeneficiaryId, survivorId)
                .SetProperty(v => v.UpdatedAt, now)
                .SetProperty(v => v.UpdatedBy, reviewedBy), ct);
    }

    private async Task MoveEnrollmentsAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy,
        DateTime now, CancellationToken ct)
    {
        var duplicateEnrollments = db.FacilityBeneficiaries.IgnoreQueryFilters()
            .Where(e => e.BeneficiaryId == duplicateId);
        var survivorEnrollments = db.FacilityBeneficiaries.IgnoreQueryFilters()
            .Where(e => e.BeneficiaryId == survivorId);

        // A facility where the survivor already has a row keeps that row; the duplicate row stays.
        await duplicateEnrollments
            .Where(e => !survivorEnrollments.Any(s => s.FacilityId == e.FacilityId))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(e => e.BeneficiaryId, survivorId)
                .SetProperty(e => e.UpdatedAt, now)
                .SetProperty(e => e.UpdatedBy, reviewedBy), ct);

        // An inactive survivor enrollment is reactivated when the duplicate was active there.
        await survivorEnrollments
            .Where(s => !s.IsActive &&
                db.FacilityBeneficiaries.IgnoreQueryFilters().Any(d =>
                    d.BeneficiaryId == duplicateId && d.FacilityId == s.FacilityId && d.IsActive))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(e => e.IsActive, true)
                .SetProperty(e => e.UpdatedAt, now)
                .SetProperty(e => e.UpdatedBy, reviewedBy), ct);
    }

    private async Task MoveGroupMembershipsAsync(Guid duplicateId, Guid survivorId,
        Guid reviewedBy, DateTime now, CancellationToken ct)
    {
        var duplicateMemberships = db.BeneficiaryGroups.IgnoreQueryFilters()
            .Where(m => m.BeneficiaryId == duplicateId);
        var survivorMemberships = db.BeneficiaryGroups.IgnoreQueryFilters()
            .Where(m => m.BeneficiaryId == survivorId);

        // One group per facility: where the survivor already has a membership in that facility,
        // keep the survivor's and hard delete the duplicate's membership.
        await duplicateMemberships
            .Where(m => survivorMemberships.Any(s => s.FacilityId == m.FacilityId))
            .ExecuteDeleteAsync(ct);

        // All remaining memberships are in facilities where the survivor has no group:
        // move them to the survivor, leaving GroupId and FacilityId untouched.
        await duplicateMemberships
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(m => m.BeneficiaryId, survivorId)
                .SetProperty(m => m.UpdatedAt, now)
                .SetProperty(m => m.UpdatedBy, reviewedBy), ct);
    }

    private Task MoveIdentitiesAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy,
        DateTime now, CancellationToken ct) =>
        db.BeneficiaryIdentities.IgnoreQueryFilters()
            .Where(i => i.BeneficiaryId == duplicateId &&
                !db.BeneficiaryIdentities.IgnoreQueryFilters().Any(s =>
                    s.BeneficiaryId == survivorId && s.IdentityTypeId == i.IdentityTypeId))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(i => i.BeneficiaryId, survivorId)
                .SetProperty(i => i.UpdatedAt, now)
                .SetProperty(i => i.UpdatedBy, reviewedBy), ct);

    private async Task MergeProfilesAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy,
        DateTime now, CancellationToken ct)
    {
        var duplicateProfile = await db.BeneficiaryProfiles.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(p => p.BeneficiaryId == duplicateId, ct);
        if (duplicateProfile is null) return;

        var survivorProfile = await db.BeneficiaryProfiles.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(p => p.BeneficiaryId == survivorId, ct);

        if (survivorProfile is null)
        {
            await db.BeneficiaryProfiles.IgnoreQueryFilters()
                .Where(p => p.Id == duplicateProfile.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.BeneficiaryId, survivorId)
                    .SetProperty(p => p.UpdatedAt, now)
                    .SetProperty(p => p.UpdatedBy, reviewedBy), ct);
            return;
        }

        var trackedSurvivor = await db.BeneficiaryProfiles
            .FirstAsync(p => p.Id == survivorProfile.Id, ct);
        trackedSurvivor.FillMissingFrom(duplicateProfile);
        db.Entry(trackedSurvivor).Property(p => p.UpdatedBy).CurrentValue = reviewedBy;
    }

    private Task MoveDisabilitiesAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy,
        DateTime now, CancellationToken ct) =>
        db.BeneficiaryDisabilities.IgnoreQueryFilters()
            .Where(d => d.BeneficiaryId == duplicateId &&
                !db.BeneficiaryDisabilities.IgnoreQueryFilters().Any(s =>
                    s.BeneficiaryId == survivorId && s.DisabilityTypeId == d.DisabilityTypeId))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.BeneficiaryId, survivorId)
                .SetProperty(d => d.UpdatedAt, now)
                .SetProperty(d => d.UpdatedBy, reviewedBy), ct);

    private Task MoveChronicDiseasesAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy,
        DateTime now, CancellationToken ct) =>
        db.BeneficiaryChronicDiseases.IgnoreQueryFilters()
            .Where(d => d.BeneficiaryId == duplicateId &&
                !db.BeneficiaryChronicDiseases.IgnoreQueryFilters().Any(s =>
                    s.BeneficiaryId == survivorId && s.ChronicDiseaseId == d.ChronicDiseaseId))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(d => d.BeneficiaryId, survivorId)
                .SetProperty(d => d.UpdatedAt, now)
                .SetProperty(d => d.UpdatedBy, reviewedBy), ct);

    private async Task MergeSubscriptionsAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy,
        DateTime now, CancellationToken ct)
    {
        var duplicateSubscribers = db.ActivityLogSubscribers.IgnoreQueryFilters()
            .Where(s => s.BeneficiaryId == duplicateId);
        // Only active survivor subscriptions count as unique conflicts.
        var survivorSubscribers = db.ActivityLogSubscribers.IgnoreQueryFilters()
            .Where(s => s.BeneficiaryId == survivorId && s.IsActive);

        // Logs the survivor is not actively subscribed to: the whole subscriber row moves.
        await duplicateSubscribers
            .Where(s => !survivorSubscribers.Any(x => x.ActivityLogId == s.ActivityLogId))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.BeneficiaryId, survivorId)
                .SetProperty(s => s.UpdatedAt, now)
                .SetProperty(s => s.UpdatedBy, reviewedBy), ct);

        // The remaining duplicate subscribers are exactly the colliding logs
        // (the survivor has an active subscription there).
        var colliding = await duplicateSubscribers
            .Select(s => new { s.Id, s.ActivityLogId })
            .ToListAsync(ct);
        if (colliding.Count == 0) return;

        var survivorSubscriberByLog = await survivorSubscribers
            .ToDictionaryAsync(s => s.ActivityLogId, s => s.Id, ct);

        foreach (var duplicateSubscriber in colliding)
        {
            var survivorSubscriberId = survivorSubscriberByLog[duplicateSubscriber.ActivityLogId];

            // Attendance for a session the survivor has no row for moves to the survivor subscriber.
            await db.ActivityLogAttendances.IgnoreQueryFilters()
                .Where(a => a.ActivityLogSubscriberId == duplicateSubscriber.Id &&
                    !db.ActivityLogAttendances.IgnoreQueryFilters().Any(x =>
                        x.ActivityLogSubscriberId == survivorSubscriberId &&
                        x.ActivityLogSessionId == a.ActivityLogSessionId))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.ActivityLogSubscriberId, survivorSubscriberId)
                    .SetProperty(a => a.UpdatedAt, now)
                    .SetProperty(a => a.UpdatedBy, reviewedBy), ct);

            // Deactivate the duplicate subscriber instead of deleting it.
            // Its attendance rows stay for history; non-colliding sessions were re-pointed above.
            await db.ActivityLogSubscribers.IgnoreQueryFilters()
                .Where(s => s.Id == duplicateSubscriber.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(s => s.IsActive, false)
                    .SetProperty(s => s.UpdatedAt, now)
                    .SetProperty(s => s.UpdatedBy, reviewedBy), ct);
        }
    }

    private static bool IsMergeConflict(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is UniqueViolationException) return true;
            if (current is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation
                    or PostgresErrorCodes.SerializationFailure
                    or PostgresErrorCodes.DeadlockDetected })
                return true;
        }

        return false;
    }
}
