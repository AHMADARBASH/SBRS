using Microsoft.EntityFrameworkCore;
using Npgsql;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Beneficiaries.Commands;
using SBRS.Domain.Entities;
using SBRS.Domain.Enums;
using SBRS.Domain.Exceptions;
using SBRS.Infrastructure.Persistence;
using Xunit;

namespace SBRS.Tests.Beneficiaries.Merge;

[Collection(PostgresCollection.Name)]
public sealed class BeneficiaryMergeTests(PostgresDatabaseFixture fixture) : MergeTestBase(fixture)
{
    [Fact]
    public async Task ConfirmSame_moves_children_and_marks_the_duplicate()
    {
        var (duplicate, survivor) = await SeedPairAsync();
        var visit = MergeTestData.Visit(Seed.FacilityB, duplicate.Id, new DateOnly(2026, 3, 1));
        var enrollment = MergeTestData.Enrollment(duplicate.Id, Seed.FacilityC, new DateOnly(2024, 2, 2));
        await SaveAsync(visit, enrollment);

        var handler = CreateConfirmSameHandler(Seed.FacilityA);
        await handler.Handle(new ConfirmBeneficiarySameCommand(duplicate.Id, survivor.Id), default);
        Db.ChangeTracker.Clear();

        var merged = await LoadBeneficiaryAsync(duplicate.Id);
        Assert.Equal(BeneficiaryMatchReviewStatus.MergedIntoExisting, merged.MatchReviewStatus);
        Assert.Equal(survivor.Id, merged.MergedIntoBeneficiaryId);
        Assert.False(merged.IsActive);
        Assert.Equal(UserId, merged.ReviewedBy);
        Assert.Equal(UserId, merged.UpdatedBy);

        var movedVisit = await Db.Visits.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.Id == visit.Id);
        Assert.Equal(survivor.Id, movedVisit.BeneficiaryId);
        Assert.Equal(UserId, movedVisit.UpdatedBy);

        var movedEnrollment = await Db.FacilityBeneficiaries.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.Id == enrollment.Id);
        Assert.Equal(survivor.Id, movedEnrollment.BeneficiaryId);
        Assert.Equal(UserId, movedEnrollment.UpdatedBy);
    }

    [Fact]
    public async Task Visits_colliding_with_an_active_survivor_visit_are_skipped_but_inactive_ones_move()
    {
        var (duplicate, survivor) = await SeedPairAsync();
        var visitDate = new DateOnly(2026, 3, 2);

        var survivorVisit = MergeTestData.Visit(Seed.FacilityA, survivor.Id, visitDate);
        var duplicateCollision = MergeTestData.Visit(Seed.FacilityA, duplicate.Id, visitDate);
        var duplicateOtherFacility = MergeTestData.Visit(Seed.FacilityB, duplicate.Id, visitDate);
        var duplicateInactiveCollision = MergeTestData.Visit(Seed.FacilityA, duplicate.Id, visitDate);
        duplicateInactiveCollision.Deactivate();

        await SaveAsync(survivorVisit, duplicateCollision, duplicateOtherFacility,
            duplicateInactiveCollision);

        await MergeAsync(duplicate, survivor);

        var survivorVisits = await Db.Visits.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == survivor.Id)
            .ToListAsync();
        Assert.Equal(3, survivorVisits.Count);
        Assert.Contains(survivorVisits, x => x.Id == survivorVisit.Id && x.IsActive);
        Assert.Contains(survivorVisits, x => x.Id == duplicateOtherFacility.Id && x.IsActive);
        Assert.Contains(survivorVisits, x => x.Id == duplicateInactiveCollision.Id && !x.IsActive);
        Assert.DoesNotContain(survivorVisits, x => x.Id == duplicateCollision.Id);

        var duplicateVisits = await Db.Visits.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == duplicate.Id)
            .ToListAsync();
        Assert.Single(duplicateVisits);
        Assert.Equal(duplicateCollision.Id, duplicateVisits[0].Id);
        Assert.True(duplicateVisits[0].IsActive);
    }

    [Fact]
    public async Task Enrollments_move_per_facility_and_reactivate_the_survivor_row()
    {
        var (duplicate, survivor) = await SeedPairAsync();

        var survivorA = MergeTestData.Enrollment(survivor.Id, Seed.FacilityA, new DateOnly(2021, 1, 1));
        var survivorB = MergeTestData.Enrollment(survivor.Id, Seed.FacilityB, new DateOnly(2021, 1, 1));
        survivorB.Deactivate();

        var duplicateA = MergeTestData.Enrollment(duplicate.Id, Seed.FacilityA, new DateOnly(2020, 1, 1));
        var duplicateB = MergeTestData.Enrollment(duplicate.Id, Seed.FacilityB, new DateOnly(2020, 1, 1));
        var duplicateC = MergeTestData.Enrollment(duplicate.Id, Seed.FacilityC, new DateOnly(2020, 1, 1));

        await SaveAsync(survivorA, survivorB, duplicateA, duplicateB, duplicateC);
        await MergeAsync(duplicate, survivor);

        var survivorEnrollments = await Db.FacilityBeneficiaries.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == survivor.Id)
            .ToListAsync();
        Assert.Equal(3, survivorEnrollments.Count);
        Assert.Contains(survivorEnrollments, x => x.FacilityId == Seed.FacilityA && x.IsActive);
        Assert.Contains(survivorEnrollments, x => x.FacilityId == Seed.FacilityB && x.IsActive);
        Assert.Contains(survivorEnrollments, x => x.FacilityId == Seed.FacilityC && x.IsActive);

        var duplicateEnrollments = await Db.FacilityBeneficiaries.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == duplicate.Id)
            .ToListAsync();
        Assert.Equal(2, duplicateEnrollments.Count);
        Assert.Contains(duplicateEnrollments, x => x.FacilityId == Seed.FacilityA);
        Assert.Contains(duplicateEnrollments, x => x.FacilityId == Seed.FacilityB);
    }

    [Fact]
    public async Task Identity_disability_and_chronic_disease_collisions_stay_with_the_duplicate()
    {
        var (duplicate, survivor) = await SeedPairAsync();

        var duplicateIdentity1 = MergeTestData.Identity(duplicate.Id, Seed.IdentityType1, "111111111");
        var duplicateIdentity2 = MergeTestData.Identity(duplicate.Id, Seed.IdentityType2, "PASS123");
        var survivorIdentity1 = MergeTestData.Identity(survivor.Id, Seed.IdentityType1, "222222222");

        var duplicateDisability1 = MergeTestData.Disability(duplicate.Id, Seed, Seed.DisabilityType1.Id);
        var duplicateDisability2 = MergeTestData.Disability(duplicate.Id, Seed, Seed.DisabilityType2.Id);
        var survivorDisability1 = MergeTestData.Disability(survivor.Id, Seed, Seed.DisabilityType1.Id);

        var duplicateDisease1 = MergeTestData.ChronicDisease(duplicate.Id, Seed.ChronicDisease1.Id);
        var duplicateDisease2 = MergeTestData.ChronicDisease(duplicate.Id, Seed.ChronicDisease2.Id);
        var survivorDisease1 = MergeTestData.ChronicDisease(survivor.Id, Seed.ChronicDisease1.Id);

        await SaveAsync(duplicateIdentity1, duplicateIdentity2, survivorIdentity1,
            duplicateDisability1, duplicateDisability2, survivorDisability1,
            duplicateDisease1, duplicateDisease2, survivorDisease1);

        await MergeAsync(duplicate, survivor);

        var survivorIdentities = await Db.BeneficiaryIdentities.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == survivor.Id)
            .ToListAsync();
        Assert.Equal(2, survivorIdentities.Count);
        Assert.Contains(survivorIdentities, x => x.Id == survivorIdentity1.Id);
        Assert.Contains(survivorIdentities, x => x.Id == duplicateIdentity2.Id);

        var duplicateIdentities = await Db.BeneficiaryIdentities.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == duplicate.Id)
            .ToListAsync();
        Assert.Single(duplicateIdentities);
        Assert.Equal(duplicateIdentity1.Id, duplicateIdentities[0].Id);

        var survivorDisabilities = await Db.BeneficiaryDisabilities.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == survivor.Id)
            .ToListAsync();
        Assert.Equal(2, survivorDisabilities.Count);
        Assert.Contains(survivorDisabilities, x => x.Id == survivorDisability1.Id);
        Assert.Contains(survivorDisabilities, x => x.Id == duplicateDisability2.Id);

        var duplicateDisabilities = await Db.BeneficiaryDisabilities.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == duplicate.Id)
            .ToListAsync();
        Assert.Single(duplicateDisabilities);
        Assert.Equal(duplicateDisability1.Id, duplicateDisabilities[0].Id);

        var survivorDiseases = await Db.BeneficiaryChronicDiseases.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == survivor.Id)
            .ToListAsync();
        Assert.Equal(2, survivorDiseases.Count);
        Assert.Contains(survivorDiseases, x => x.Id == survivorDisease1.Id);
        Assert.Contains(survivorDiseases, x => x.Id == duplicateDisease2.Id);

        var duplicateDiseases = await Db.BeneficiaryChronicDiseases.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == duplicate.Id)
            .ToListAsync();
        Assert.Single(duplicateDiseases);
        Assert.Equal(duplicateDisease1.Id, duplicateDiseases[0].Id);
    }

    [Fact]
    public async Task Profile_moves_when_the_survivor_has_none()
    {
        var (duplicate, survivor) = await SeedPairAsync();
        var profile = MergeTestData.Profile(duplicate.Id, Seed, "0999999999", "dup work");
        await SaveAsync(profile);

        await MergeAsync(duplicate, survivor);

        var moved = await Db.BeneficiaryProfiles.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.Id == profile.Id);
        Assert.Equal(survivor.Id, moved.BeneficiaryId);
        Assert.Equal(UserId, moved.UpdatedBy);
    }

    [Fact]
    public async Task Profile_fills_only_missing_fields_when_both_exist()
    {
        var (duplicate, survivor) = await SeedPairAsync();
        var duplicateProfile = MergeTestData.Profile(duplicate.Id, Seed, "0999999999", "dup work",
            "0977777777");
        var survivorProfile = MergeTestData.Profile(survivor.Id, Seed, "0888888888", null);
        await SaveAsync(duplicateProfile, survivorProfile);

        await MergeAsync(duplicate, survivor);

        var survivorAfter = await Db.BeneficiaryProfiles.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.Id == survivorProfile.Id);
        Assert.Equal(survivor.Id, survivorAfter.BeneficiaryId);
        Assert.Equal("0888888888", survivorAfter.PhoneNumber1);
        Assert.Equal("0977777777", survivorAfter.PhoneNumber2);
        Assert.Equal("dup work", survivorAfter.CurrentWork);
        Assert.Equal(UserId, survivorAfter.UpdatedBy);

        var duplicateAfter = await Db.BeneficiaryProfiles.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.Id == duplicateProfile.Id);
        Assert.Equal(duplicate.Id, duplicateAfter.BeneficiaryId);
        Assert.Equal("0999999999", duplicateAfter.PhoneNumber1);
        Assert.Equal("0977777777", duplicateAfter.PhoneNumber2);
    }

    [Fact]
    public async Task Earlier_merges_are_repointed_and_the_earliest_enrollment_date_wins()
    {
        var (duplicate, survivor) = await SeedPairAsync(
            new DateOnly(2020, 5, 1), new DateOnly(2022, 6, 1));

        var earlier = MergeTestData.Beneficiary(Seed, Seed.FacilityC,
            BeneficiaryMatchReviewStatus.PendingReview, 1, new DateOnly(2019, 1, 1),
            "سالم", "أحمد", "العلي");
        earlier.MergeInto(duplicate.Id, UserId);
        await SaveAsync(earlier);

        await MergeAsync(duplicate, survivor);

        var survivorAfter = await LoadBeneficiaryAsync(survivor.Id);
        Assert.Equal(new DateOnly(2020, 5, 1), survivorAfter.EnrollmentDate);
        Assert.Equal(UserId, survivorAfter.UpdatedBy);

        var duplicateAfter = await LoadBeneficiaryAsync(duplicate.Id);
        Assert.Equal(survivor.Id, duplicateAfter.MergedIntoBeneficiaryId);

        var earlierAfter = await LoadBeneficiaryAsync(earlier.Id);
        Assert.Equal(survivor.Id, earlierAfter.MergedIntoBeneficiaryId);
        Assert.NotEqual(duplicate.Id, earlierAfter.MergedIntoBeneficiaryId);
    }

    [Fact]
    public async Task Subscription_collisions_move_attendance_and_remove_the_duplicate_subscriber()
    {
        var (duplicate, survivor) = await SeedPairAsync();

        var survivorSubscriber1 = MergeTestData.Subscriber(survivor.Id, Seed.ActivityLog1.Id);
        var duplicateSubscriber1 = MergeTestData.Subscriber(duplicate.Id, Seed.ActivityLog1.Id);
        var duplicateSubscriber2 = MergeTestData.Subscriber(duplicate.Id, Seed.ActivityLog2.Id);

        var survivorAttendance1 = MergeTestData.Attendance(Seed.Session1.Id, survivorSubscriber1.Id);
        var duplicateCollidingAttendance = MergeTestData.Attendance(Seed.Session1.Id, duplicateSubscriber1.Id);
        var duplicateMovedAttendance = MergeTestData.Attendance(Seed.Session2.Id, duplicateSubscriber1.Id);
        var movedSubscriberAttendance = MergeTestData.Attendance(Seed.Session1.Id, duplicateSubscriber2.Id);

        await SaveAsync(survivorSubscriber1, duplicateSubscriber1, duplicateSubscriber2,
            survivorAttendance1, duplicateCollidingAttendance, duplicateMovedAttendance,
            movedSubscriberAttendance);

        await MergeAsync(duplicate, survivor);

        var survivorSubscribers = await Db.ActivityLogSubscribers.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == survivor.Id)
            .ToListAsync();
        Assert.Equal(2, survivorSubscribers.Count);
        Assert.Contains(survivorSubscribers, x => x.Id == survivorSubscriber1.Id);
        Assert.Contains(survivorSubscribers, x => x.Id == duplicateSubscriber2.Id);
        Assert.DoesNotContain(survivorSubscribers, x => x.Id == duplicateSubscriber1.Id);

        var survivorAttendanceSessions = await Db.ActivityLogAttendances.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.ActivityLogSubscriberId == survivorSubscriber1.Id)
            .Select(x => x.ActivityLogSessionId)
            .ToListAsync();
        Assert.Equal(2, survivorAttendanceSessions.Count);
        Assert.Contains(Seed.Session1.Id, survivorAttendanceSessions);
        Assert.Contains(Seed.Session2.Id, survivorAttendanceSessions);

        var collidingAttendanceExists = await Db.ActivityLogAttendances.IgnoreQueryFilters().AsNoTracking()
            .AnyAsync(x => x.Id == duplicateCollidingAttendance.Id);
        Assert.False(collidingAttendanceExists);

        var movedAttendance = await Db.ActivityLogAttendances.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.Id == movedSubscriberAttendance.Id);
        Assert.Equal(duplicateSubscriber2.Id, movedAttendance.ActivityLogSubscriberId);
    }

    [Fact]
    public async Task Cross_facility_rows_move_to_the_survivor()
    {
        var duplicate = MergeTestData.Beneficiary(Seed, Seed.FacilityA,
            BeneficiaryMatchReviewStatus.PendingReview, 1);
        var survivor = MergeTestData.Beneficiary(Seed, Seed.FacilityC,
            BeneficiaryMatchReviewStatus.NoMatchFound, 0);
        await SaveAsync(duplicate, survivor);

        var visitA = MergeTestData.Visit(Seed.FacilityA, duplicate.Id, new DateOnly(2026, 1, 1));
        var visitB = MergeTestData.Visit(Seed.FacilityB, duplicate.Id, new DateOnly(2026, 1, 2));
        var enrollmentA = MergeTestData.Enrollment(duplicate.Id, Seed.FacilityA, new DateOnly(2023, 1, 1));
        var enrollmentB = MergeTestData.Enrollment(duplicate.Id, Seed.FacilityB, new DateOnly(2023, 1, 1));
        await SaveAsync(visitA, visitB, enrollmentA, enrollmentB);

        await MergeAsync(duplicate, survivor);

        var survivorVisits = await Db.Visits.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == survivor.Id)
            .Select(x => x.Id)
            .ToListAsync();
        Assert.Equal(2, survivorVisits.Count);
        Assert.Contains(visitA.Id, survivorVisits);
        Assert.Contains(visitB.Id, survivorVisits);

        var survivorEnrollments = await Db.FacilityBeneficiaries.IgnoreQueryFilters().AsNoTracking()
            .Where(x => x.BeneficiaryId == survivor.Id)
            .Select(x => x.Id)
            .ToListAsync();
        Assert.Equal(2, survivorEnrollments.Count);
        Assert.Contains(enrollmentA.Id, survivorEnrollments);
        Assert.Contains(enrollmentB.Id, survivorEnrollments);
    }

    [Fact]
    public async Task Guard_rejects_the_same_beneficiary()
    {
        var id = Guid.NewGuid();
        await Assert.ThrowsAsync<DomainException>(() =>
            CreateMergeService().MergeAsync(id, id, UserId, default));
    }

    [Fact]
    public async Task Guard_rejects_unknown_duplicate()
    {
        var (_, survivor) = await SeedPairAsync();
        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateMergeService().MergeAsync(Guid.NewGuid(), survivor.Id, UserId, default));
    }

    [Fact]
    public async Task Guard_rejects_an_already_merged_duplicate()
    {
        var (duplicate, survivor) = await SeedPairAsync();
        duplicate.MergeInto(survivor.Id, UserId);
        await UpdateAsync(duplicate);

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateMergeService().MergeAsync(duplicate.Id, survivor.Id, UserId, default));
    }

    [Fact]
    public async Task Guard_rejects_a_survivor_that_was_merged_away()
    {
        var (duplicate, survivor) = await SeedPairAsync();
        var other = MergeTestData.Beneficiary(Seed, Seed.FacilityC,
            BeneficiaryMatchReviewStatus.PendingReview, 1, firstName: "سالم");
        survivor.SetMatchReview(BeneficiaryMatchReviewStatus.PendingReview, 2);
        survivor.MergeInto(other.Id, UserId);
        await SaveAsync(other);
        await UpdateAsync(survivor);

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateMergeService().MergeAsync(duplicate.Id, survivor.Id, UserId, default));
    }

    [Fact]
    public async Task Guard_rejects_a_duplicate_without_a_pending_review()
    {
        var duplicate = MergeTestData.Beneficiary(Seed, Seed.FacilityA,
            BeneficiaryMatchReviewStatus.NoMatchFound, 0);
        var survivor = MergeTestData.Beneficiary(Seed, Seed.FacilityB,
            BeneficiaryMatchReviewStatus.NoMatchFound, 0, firstName: "علي");
        await SaveAsync(duplicate, survivor);

        await Assert.ThrowsAsync<DomainException>(() =>
            CreateMergeService().MergeAsync(duplicate.Id, survivor.Id, UserId, default));
    }

    [Fact]
    public async Task ConfirmSame_handler_rejects_an_already_merged_duplicate()
    {
        var (duplicate, survivor) = await SeedPairAsync();
        duplicate.MergeInto(survivor.Id, UserId);
        await UpdateAsync(duplicate);

        var handler = CreateConfirmSameHandler(Seed.FacilityA);
        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.Handle(new ConfirmBeneficiarySameCommand(duplicate.Id, survivor.Id), default));
    }

    [Fact]
    public async Task ConfirmSame_handler_hides_a_record_registered_by_another_facility()
    {
        var (duplicate, survivor) = await SeedPairAsync();
        var handler = CreateConfirmSameHandler(Seed.FacilityB);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new ConfirmBeneficiarySameCommand(duplicate.Id, survivor.Id), default));
    }

    [Fact]
    public async Task A_database_failure_rolls_back_every_move()
    {
        var (duplicate, survivor) = await SeedPairAsync();
        var identity = MergeTestData.Identity(duplicate.Id, Seed.IdentityType1, "111111111");
        var visit = MergeTestData.Visit(Seed.FacilityB, duplicate.Id, new DateOnly(2026, 4, 1));
        await SaveAsync(identity, visit);

        var suffix = Guid.NewGuid().ToString("N");
        var function = $"block_identity_update_{suffix}";
        var trigger = $"trg_block_identity_update_{suffix}";

#pragma warning disable EF1002, EF1003
        try
        {
            await Db.Database.ExecuteSqlRawAsync(
                $"CREATE FUNCTION {function}() RETURNS trigger LANGUAGE plpgsql AS $$ " +
                "BEGIN RAISE EXCEPTION 'blocked identity update'; END; $$");
            await Db.Database.ExecuteSqlRawAsync(
                $"CREATE TRIGGER {trigger} BEFORE UPDATE ON beneficiary_identities " +
                $"FOR EACH ROW EXECUTE FUNCTION {function}()");

            var exception = await Record.ExceptionAsync(() =>
                CreateMergeService().MergeAsync(duplicate.Id, survivor.Id, UserId, default));
            Assert.NotNull(exception);
            Assert.Contains("blocked identity update", exception!.ToString());
        }
        finally
        {
            await Db.Database.ExecuteSqlRawAsync(
                $"DROP TRIGGER IF EXISTS {trigger} ON beneficiary_identities");
            await Db.Database.ExecuteSqlRawAsync($"DROP FUNCTION IF EXISTS {function}()");
        }
#pragma warning restore EF1002, EF1003

        Db.ChangeTracker.Clear();

        var duplicateAfter = await LoadBeneficiaryAsync(duplicate.Id);
        Assert.Equal(BeneficiaryMatchReviewStatus.PendingReview, duplicateAfter.MatchReviewStatus);
        Assert.Null(duplicateAfter.MergedIntoBeneficiaryId);
        Assert.True(duplicateAfter.IsActive);

        var identityAfter = await Db.BeneficiaryIdentities.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.Id == identity.Id);
        Assert.Equal(duplicate.Id, identityAfter.BeneficiaryId);

        var visitAfter = await Db.Visits.IgnoreQueryFilters().AsNoTracking()
            .SingleAsync(x => x.Id == visit.Id);
        Assert.Equal(duplicate.Id, visitAfter.BeneficiaryId);
    }

    [Theory]
    [InlineData("23505")]
    [InlineData("40001")]
    [InlineData("40P01")]
    public async Task Database_conflicts_are_reported_as_a_conflict_exception(string sqlState)
    {
        var (duplicate, survivor) = await SeedPairAsync();
        var identity = MergeTestData.Identity(duplicate.Id, Seed.IdentityType1, "111111111");
        await SaveAsync(identity);

        var suffix = Guid.NewGuid().ToString("N");
        var function = $"force_merge_conflict_{suffix}";
        var trigger = $"trg_force_merge_conflict_{suffix}";

#pragma warning disable EF1002, EF1003
        try
        {
            await Db.Database.ExecuteSqlRawAsync(
                $"CREATE FUNCTION {function}() RETURNS trigger LANGUAGE plpgsql AS $$ " +
                $"BEGIN RAISE EXCEPTION USING ERRCODE = '{sqlState}', MESSAGE = 'forced conflict'; END; $$");
            await Db.Database.ExecuteSqlRawAsync(
                $"CREATE TRIGGER {trigger} BEFORE UPDATE ON beneficiary_identities " +
                $"FOR EACH ROW EXECUTE FUNCTION {function}()");

            var exception = await Assert.ThrowsAsync<ConflictException>(() =>
                CreateMergeService().MergeAsync(duplicate.Id, survivor.Id, UserId, default));
            Assert.Contains("retry", exception.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            await Db.Database.ExecuteSqlRawAsync(
                $"DROP TRIGGER IF EXISTS {trigger} ON beneficiary_identities");
            await Db.Database.ExecuteSqlRawAsync($"DROP FUNCTION IF EXISTS {function}()");
        }
#pragma warning restore EF1002, EF1003

        Db.ChangeTracker.Clear();
        var duplicateAfter = await LoadBeneficiaryAsync(duplicate.Id);
        Assert.Equal(BeneficiaryMatchReviewStatus.PendingReview, duplicateAfter.MatchReviewStatus);
        Assert.Null(duplicateAfter.MergedIntoBeneficiaryId);
    }

    [Fact]
    public async Task Every_beneficiary_foreign_key_table_is_covered_by_the_merge()
    {
        var uncovered = BeneficiaryMergeCoverage.FindUncoveredForeignKeys(Db.Model);
        Assert.Empty(uncovered);
    }

    private async Task<(BeneficiaryEntity Duplicate, BeneficiaryEntity Survivor)> SeedPairAsync(
        DateOnly? duplicateEnrollment = null, DateOnly? survivorEnrollment = null)
    {
        var duplicate = MergeTestData.Beneficiary(Seed, Seed.FacilityA,
            BeneficiaryMatchReviewStatus.PendingReview, 1, duplicateEnrollment);
        var survivor = MergeTestData.Beneficiary(Seed, Seed.FacilityB,
            BeneficiaryMatchReviewStatus.NoMatchFound, 0, survivorEnrollment);
        await SaveAsync(duplicate, survivor);
        return (duplicate, survivor);
    }

    private async Task MergeAsync(BeneficiaryEntity duplicate, BeneficiaryEntity survivor)
    {
        await CreateMergeService().MergeAsync(duplicate.Id, survivor.Id, UserId, default);
        Db.ChangeTracker.Clear();
    }

    private Task<BeneficiaryEntity> LoadBeneficiaryAsync(Guid id) =>
        Db.Beneficiaries.IgnoreQueryFilters().AsNoTracking().SingleAsync(x => x.Id == id);
}
