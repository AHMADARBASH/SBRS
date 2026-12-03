using SBRS.Domain.Common;
using SBRS.Domain.Entities;
using SBRS.Domain.Enums;
using SBRS.Infrastructure.Persistence;

namespace SBRS.Tests.Beneficiaries.Merge;

public sealed class MergeTestSeed
{
    public Guid AreaId { get; private init; }
    public Guid NationalityId { get; private init; }
    public Guid FacilityA { get; private init; }
    public Guid FacilityB { get; private init; }
    public Guid FacilityC { get; private init; }
    public IdentityTypeEntity IdentityType1 { get; private init; } = default!;
    public IdentityTypeEntity IdentityType2 { get; private init; } = default!;
    public DisabilityTypeEntity DisabilityType1 { get; private init; } = default!;
    public DisabilityTypeEntity DisabilityType2 { get; private init; } = default!;
    public DisabilityReasonEntity DisabilityReason { get; private init; } = default!;
    public ChronicDiseaseEntity ChronicDisease1 { get; private init; } = default!;
    public ChronicDiseaseEntity ChronicDisease2 { get; private init; } = default!;
    public BeneficiaryStatusEntity Status { get; private init; } = default!;
    public ActivityLogEntity ActivityLog1 { get; private init; } = default!;
    public ActivityLogEntity ActivityLog2 { get; private init; } = default!;
    public ActivityLogSessionEntity Session1 { get; private init; } = default!;
    public ActivityLogSessionEntity Session2 { get; private init; } = default!;

    public static async Task<MergeTestSeed> CreateAsync(AppDbContext db)
    {
        var country = new CountryEntity("سوريا", "Syria", "SY") { Id = Guid.NewGuid() };
        var city = new CityEntity(country.Id, "دمشق", "Damascus", "DAM", "DAM") { Id = Guid.NewGuid() };
        var region = new RegionEntity(city.Id, "دمشق", "Damascus", "DM") { Id = Guid.NewGuid() };
        var district = new DistrictEntity(region.Id, "المزة", "Mazzeh", "MZ") { Id = Guid.NewGuid() };
        var area = new AreaEntity(district.Id, city.Id, "المزة", "Mazzeh", "MZ-1") { Id = Guid.NewGuid() };

        var organization = new OrganizationEntity("منظمة", "Organization", "ORG") { Id = Guid.NewGuid() };
        var branch = new BranchEntity(organization.Id, "فرع", "Branch", "BR", true) { Id = Guid.NewGuid() };
        var sector = new SectorEntity("قطاع", "Sector", "SEC") { Id = Guid.NewGuid() };
        var facilityCategory = new FacilityCategoryEntity(sector.Id, "فئة", "Category", "CAT")
            { Id = Guid.NewGuid() };
        var facilityType = new FacilityTypeEntity("نوع", "Type", "TYP") { Id = Guid.NewGuid() };
        var partner = new PartnerEntity("شريك", "Partner", "PRT") { Id = Guid.NewGuid() };

        var facilityA = new FacilityEntity(branch.Id, area.Id, facilityType.Id, partner.Id,
            facilityCategory.Id, "مرفق أ", "Facility A", "FA") { Id = Guid.NewGuid() };
        var facilityB = new FacilityEntity(branch.Id, area.Id, facilityType.Id, partner.Id,
            facilityCategory.Id, "مرفق ب", "Facility B", "FB") { Id = Guid.NewGuid() };
        var facilityC = new FacilityEntity(branch.Id, area.Id, facilityType.Id, partner.Id,
            facilityCategory.Id, "مرفق ج", "Facility C", "FC") { Id = Guid.NewGuid() };

        var nationality = new NationalityEntity("سوري", "Syrian") { Id = Guid.NewGuid() };
        var identityType1 = new IdentityTypeEntity("هوية وطنية", "National ID", "NID", @"^\d{9}$")
            { Id = Guid.NewGuid() };
        var identityType2 = new IdentityTypeEntity("جواز سفر", "Passport", "PASS", @"^[A-Z0-9]{6,9}$")
            { Id = Guid.NewGuid() };
        var disabilityType1 = new DisabilityTypeEntity("حركي", "Motor") { Id = Guid.NewGuid() };
        var disabilityType2 = new DisabilityTypeEntity("بصري", "Visual") { Id = Guid.NewGuid() };
        var disabilityReason = new DisabilityReasonEntity("مرض", "Disease", "DIS") { Id = Guid.NewGuid() };
        var chronicDisease1 = new ChronicDiseaseEntity("سكري", "Diabetes", "DB") { Id = Guid.NewGuid() };
        var chronicDisease2 = new ChronicDiseaseEntity("ضغط", "Hypertension", "HT") { Id = Guid.NewGuid() };
        var status = new BeneficiaryStatusEntity("غير متاح", "Not available", "NOT_AVAILABLE")
            { Id = Guid.NewGuid() };

        var activityCategory = new ActivityCategoryEntity(facilityCategory.Id, "فئة نشاط", "Activity category", false)
            { Id = Guid.NewGuid() };
        var activity = new ActivityEntity(activityCategory.Id, "نشاط", "Activity", null)
            { Id = Guid.NewGuid() };
        var activityLog1 = new ActivityLogEntity(activity.Id, facilityA.Id,
            new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 2), false, null) { Id = Guid.NewGuid() };
        var activityLog2 = new ActivityLogEntity(activity.Id, facilityA.Id,
            new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 1), false, null) { Id = Guid.NewGuid() };
        var session1 = new ActivityLogSessionEntity(activityLog1.Id, new DateOnly(2026, 1, 1), null)
            { Id = Guid.NewGuid() };
        var session2 = new ActivityLogSessionEntity(activityLog1.Id, new DateOnly(2026, 1, 2), null)
            { Id = Guid.NewGuid() };

        db.Countries.Add(country);
        db.Cities.Add(city);
        db.Regions.Add(region);
        db.Districts.Add(district);
        db.Areas.Add(area);
        db.Organizations.Add(organization);
        db.Branches.Add(branch);
        db.Sectors.Add(sector);
        db.FacilityCategories.Add(facilityCategory);
        db.FacilityTypes.Add(facilityType);
        db.Partners.Add(partner);
        db.Facilities.AddRange(facilityA, facilityB, facilityC);
        db.Nationalities.Add(nationality);
        db.IdentityTypes.AddRange(identityType1, identityType2);
        db.DisabilityTypes.AddRange(disabilityType1, disabilityType2);
        db.DisabilityReasons.Add(disabilityReason);
        db.ChronicDiseases.AddRange(chronicDisease1, chronicDisease2);
        db.BeneficiaryStatuses.Add(status);
        db.ActivityCategories.Add(activityCategory);
        db.Activities.Add(activity);
        db.ActivityLogs.AddRange(activityLog1, activityLog2);
        db.ActivityLogSessions.AddRange(session1, session2);

        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        return new MergeTestSeed
        {
            AreaId = area.Id,
            NationalityId = nationality.Id,
            FacilityA = facilityA.Id,
            FacilityB = facilityB.Id,
            FacilityC = facilityC.Id,
            IdentityType1 = identityType1,
            IdentityType2 = identityType2,
            DisabilityType1 = disabilityType1,
            DisabilityType2 = disabilityType2,
            DisabilityReason = disabilityReason,
            ChronicDisease1 = chronicDisease1,
            ChronicDisease2 = chronicDisease2,
            Status = status,
            ActivityLog1 = activityLog1,
            ActivityLog2 = activityLog2,
            Session1 = session1,
            Session2 = session2
        };
    }
}

internal static class MergeTestData
{
    private static int _code = 1;

    public static BeneficiaryEntity Beneficiary(MergeTestSeed seed, Guid registrationFacilityId,
        BeneficiaryMatchReviewStatus status = BeneficiaryMatchReviewStatus.NoMatchFound,
        int disambiguator = 0, DateOnly? enrollmentDate = null,
        string firstName = "محمد", string fatherName = "أحمد", string lastName = "العلي",
        string motherName = "فاطمة", DateOnly? birthDate = null)
    {
        var code = Interlocked.Increment(ref _code);
        return new BeneficiaryEntity(firstName, fatherName, lastName, motherName,
            birthDate ?? new DateOnly(1990, 5, 4), false, true,
            enrollmentDate ?? new DateOnly(2020, 1, 1),
            seed.AreaId, seed.NationalityId, code, $"TST-{code}", registrationFacilityId,
            disambiguator, status)
        {
            Id = Guid.NewGuid()
        };
    }

    public static BeneficiaryProfileEntity Profile(Guid beneficiaryId, MergeTestSeed seed,
        string? phone1 = null, string? currentWork = null, string? phone2 = null) =>
        new(beneficiaryId, phone1, phone2, false, null, null, null, false, seed.Status.Id,
            currentWork, null, null, null, null, null, null)
        {
            Id = Guid.NewGuid()
        };

    public static BeneficiaryIdentityEntity Identity(Guid beneficiaryId, IdentityTypeEntity type,
        string value) =>
        new(beneficiaryId, type, value) { Id = Guid.NewGuid() };

    public static BeneficiaryDisabilityEntity Disability(Guid beneficiaryId, MergeTestSeed seed,
        Guid disabilityTypeId) =>
        new(beneficiaryId, disabilityTypeId, seed.DisabilityReason.Id) { Id = Guid.NewGuid() };

    public static BeneficiaryChronicDiseaseEntity ChronicDisease(Guid beneficiaryId, Guid chronicDiseaseId) =>
        new(beneficiaryId, chronicDiseaseId) { Id = Guid.NewGuid() };

    public static VisitEntity Visit(Guid facilityId, Guid beneficiaryId, DateOnly visitDate) =>
        new(facilityId, beneficiaryId, visitDate, null, null, null) { Id = Guid.NewGuid() };

    public static FacilityBeneficiaryEntity Enrollment(Guid beneficiaryId, Guid facilityId,
        DateOnly enrolledOn) =>
        new(beneficiaryId, facilityId, enrolledOn) { Id = Guid.NewGuid() };

    public static ActivityLogSubscriberEntity Subscriber(Guid beneficiaryId, Guid activityLogId) =>
        new(beneficiaryId, activityLogId) { Id = Guid.NewGuid() };

    public static ActivityLogAttendanceEntity Attendance(Guid sessionId, Guid subscriberId) =>
        new(sessionId, subscriberId, true) { Id = Guid.NewGuid() };
}
