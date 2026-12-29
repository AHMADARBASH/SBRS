using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Interfaces;
using SBRS.Domain.Common;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;
using SBRS.Infrastructure.Identity;
using System.Net;


namespace SBRS.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options), IUnitOfWork
    {
        public DbSet<OrganizationEntity> Organizations => Set<OrganizationEntity>();
        public DbSet<CountryEntity> Countries => Set<CountryEntity>();
        public DbSet<CityEntity> Cities => Set<CityEntity>();
        public DbSet<RegionEntity> Regions => Set<RegionEntity>();
        public DbSet<DistrictEntity> Districts => Set<DistrictEntity>();
        public DbSet<AreaEntity> Areas => Set<AreaEntity>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<BranchEntity> Branches => Set<BranchEntity>();
        public DbSet<FacilityEntity> Facilities => Set<FacilityEntity>();
        public DbSet<AddressEntity> Addresses => Set<AddressEntity>();
        public DbSet<FacilityTypeEntity> FacilityTypes => Set<FacilityTypeEntity>();
        public DbSet<FacilityCategoryEntity> FacilityCategories => Set<FacilityCategoryEntity>();
        public DbSet<FacilityCapabilityEntity> FacilityCapabilities => Set<FacilityCapabilityEntity>();
        public DbSet<FacilityCategoryCapabilityEntity> FacilityCategoryCapabilities => Set<FacilityCategoryCapabilityEntity>();
        public DbSet<StaffTypeEntity> StaffTypes => Set<StaffTypeEntity>();
        public DbSet<StaffEntity> Staff => Set<StaffEntity>();
        public DbSet<NationalityEntity> Nationalities => Set<NationalityEntity>();
        public DbSet<IdentityTypeEntity> IdentityTypes => Set<IdentityTypeEntity>();
        public DbSet<AccommodationTypeEntity> AccommodationTypes => Set<AccommodationTypeEntity>();
        public DbSet<DisabilityTypeEntity> DisabilityTypes => Set<DisabilityTypeEntity>();
        public DbSet<EducationTypeEntity> EducationTypes => Set<EducationTypeEntity>();
        public DbSet<PartnerEntity> Partners => Set<PartnerEntity>();
        public DbSet<FacilityPartnerEntity> FacilitiesPartners => Set<FacilityPartnerEntity>();
        public DbSet<BeneficiaryEntity> Beneficiaries => Set<BeneficiaryEntity>();
        public DbSet<FacilityBeneficiaryEntity> FacilityBeneficiaries => Set<FacilityBeneficiaryEntity>();
        public DbSet<BeneficiaryIdentityEntity> BeneficiaryIdentities => Set<BeneficiaryIdentityEntity>();
        // sensitive profile step: not reachable through any search/list feature
        public DbSet<BeneficiaryProfileEntity> BeneficiaryProfiles => Set<BeneficiaryProfileEntity>();
        public DbSet<BeneficiaryDisabilityEntity> BeneficiaryDisabilities => Set<BeneficiaryDisabilityEntity>();
        public DbSet<BeneficiaryChronicDiseaseEntity> BeneficiaryChronicDiseases => Set<BeneficiaryChronicDiseaseEntity>();
        public DbSet<BeneficiaryStatusEntity> BeneficiaryStatuses => Set<BeneficiaryStatusEntity>();
        public DbSet<MaritalStatusEntity> MaritalStatuses => Set<MaritalStatusEntity>();
        public DbSet<DisabilityReasonEntity> DisabilityReasons => Set<DisabilityReasonEntity>();
        public DbSet<ChronicDiseaseEntity> ChronicDiseases => Set<ChronicDiseaseEntity>();
        public DbSet<EducationIssueEntity> EducationIssues => Set<EducationIssueEntity>();
        public DbSet<ClinicTypeEntity> ClinicTypes => Set<ClinicTypeEntity>();
        public DbSet<ClinicEntity> Clinics => Set<ClinicEntity>();
        public DbSet<DoctorEntity> Doctors => Set<DoctorEntity>();
        public DbSet<ClinicDoctorEntity> ClinicDoctors => Set<ClinicDoctorEntity>();
        public DbSet<VisitEntity> Visits => Set<VisitEntity>();
        public DbSet<BeneficiaryConsultationEntity> BeneficiaryConsultations => Set<BeneficiaryConsultationEntity>();
        public DbSet<DiseaseCategoryEntity> DiseaseCategories => Set<DiseaseCategoryEntity>();
        public DbSet<DiseaseEntity> Diseases => Set<DiseaseEntity>();
        public DbSet<BeneficiaryConsultationDetailEntity> BeneficiaryConsultationDetails => Set<BeneficiaryConsultationDetailEntity>();
        public DbSet<MedicalServiceCategoryEntity> MedicalServiceCategories => Set<MedicalServiceCategoryEntity>();
        public DbSet<MedicalServiceEntity> MedicalServices => Set<MedicalServiceEntity>();
        public DbSet<BeneficiaryMedicalServiceEntity> BeneficiaryMedicalServices => Set<BeneficiaryMedicalServiceEntity>();
        public DbSet<EwarsEntity> Ewars => Set<EwarsEntity>();
        public DbSet<BeneficiaryEwarsEntity> BeneficiaryEwars => Set<BeneficiaryEwarsEntity>();
        public DbSet<LabTestEntity> LabTests => Set<LabTestEntity>();
        public DbSet<BeneficiaryLabTestEntity> BeneficiaryLabTests => Set<BeneficiaryLabTestEntity>();
        public DbSet<XRayEntity> XRays => Set<XRayEntity>();
        public DbSet<BeneficiaryXRayEntity> BeneficiaryXRays => Set<BeneficiaryXRayEntity>();
        public DbSet<AddressTypeEntity> AddressTypes => Set<AddressTypeEntity>();
        public DbSet<WorkingAddressEntity> WorkingAddresses => Set<WorkingAddressEntity>();
        public DbSet<SectorEntity> Sectors => Set<SectorEntity>();
        public DbSet<ActivityCategoryEntity> ActivityCategories => Set<ActivityCategoryEntity>();
        public DbSet<ActivityEntity> Activities => Set<ActivityEntity>();
        public DbSet<ActivityLogEntity> ActivityLogs => Set<ActivityLogEntity>();
        public DbSet<ActivityLogSubscriberEntity> ActivityLogSubscribers => Set<ActivityLogSubscriberEntity>();
        public DbSet<ActivityLogSessionEntity> ActivityLogSessions => Set<ActivityLogSessionEntity>();
        public DbSet<ActivityLogAttendanceEntity> ActivityLogAttendances => Set<ActivityLogAttendanceEntity>();
        public DbSet<ActivityLogStaffEntity> ActivityLogStaff => Set<ActivityLogStaffEntity>();
        public DbSet<ActivityLogStaffAttendanceEntity> ActivityLogStaffAttendances => Set<ActivityLogStaffAttendanceEntity>();
        public DbSet<ErrorLogEntity> Errors => Set<ErrorLogEntity>();
        public DbSet<AgeCategoryGroupEntity> AgeCategoryGroups => Set<AgeCategoryGroupEntity>();
        public DbSet<AgeCategoryEntity> AgeCategories => Set<AgeCategoryEntity>();
        public DbSet<GroupEntity> Groups => Set<GroupEntity>();
        public DbSet<BeneficiaryGroupEntity> BeneficiaryGroups => Set<BeneficiaryGroupEntity>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            modelBuilder.HasPostgresExtension("citext");
        }

        public Task BeginTransactionAsync(CancellationToken ct = default)
            => Database.BeginTransactionAsync(ct);

        public Task CommitAsync(CancellationToken ct = default)
            => Database.CommitTransactionAsync(ct);

        public Task RollbackAsync(CancellationToken ct = default)
            => Database.RollbackTransactionAsync(ct);

        public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                    entry.Property(e => e.CreatedAt).CurrentValue = now;
                else if (entry.State == EntityState.Modified)
                    entry.Property(e => e.UpdatedAt).CurrentValue = now;
            }

            try
            {
                return await base.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.GetBaseException() is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                // translate the provider-specific unique violation so the Application layer
                // can catch UniqueViolationException without referencing Npgsql
                throw new UniqueViolationException("A database unique constraint was violated.", ex);
            }
        }
    }
}
