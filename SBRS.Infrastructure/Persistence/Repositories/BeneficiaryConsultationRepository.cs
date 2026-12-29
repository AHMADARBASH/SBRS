using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Infrastructure.Persistence.Repositories;

public class BeneficiaryConsultationRepository(AppDbContext db) : IBeneficiaryConsultationRepository
{
    private static IQueryable<BeneficiaryConsultationEntity> WithDetails(
        IQueryable<BeneficiaryConsultationEntity> query) =>
        query.Include(c => c.Clinic).ThenInclude(cl => cl.ClinicType)
             .Include(c => c.Doctor)
             .Include(c => c.ConsultationDetails.Where(d => d.IsActive))
                .ThenInclude(d => d.Disease).ThenInclude(d => d.DiseaseCategory)
             .Include(c => c.MedicalServices.Where(m => m.IsActive))
                .ThenInclude(m => m.MedicalService).ThenInclude(s => s.Category)
             .Include(c => c.Ewars.Where(e => e.IsActive))
                .ThenInclude(e => e.Ewars)
             .Include(c => c.LabTests.Where(l => l.IsActive))
                .ThenInclude(l => l.LabTest)
             .Include(c => c.XRays.Where(x => x.IsActive))
                .ThenInclude(x => x.XRay);

    private IQueryable<BeneficiaryConsultationEntity> Scoped(Guid facilityId) =>
        db.BeneficiaryConsultations.Where(c =>
            db.Visits.Any(v => v.Id == c.VisitId && v.FacilityId == facilityId));

    // Read scope follows the visit beneficiary's active enrollment at the user's facility,
    // not the facility where the visit happened.
    private IQueryable<BeneficiaryConsultationEntity> ScopedByEnrollment(Guid facilityId) =>
        db.BeneficiaryConsultations.Where(c =>
            db.Visits.Any(v => v.Id == c.VisitId && v.IsActive &&
                db.FacilityBeneficiaries.Any(e =>
                    e.FacilityId == facilityId && e.IsActive &&
                    (e.BeneficiaryId == v.BeneficiaryId ||
                     db.Beneficiaries.Any(b => b.Id == v.BeneficiaryId &&
                         b.MergedIntoBeneficiaryId == e.BeneficiaryId)))));

    public Task<BeneficiaryConsultationEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(Scoped(facilityId))
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive, ct);

    public Task<BeneficiaryConsultationEntity?> GetByIdForReadAsync(Guid id, Guid facilityId, CancellationToken ct) =>
        WithDetails(ScopedByEnrollment(facilityId).AsNoTracking())
            .FirstOrDefaultAsync(c => c.Id == id && c.IsActive, ct);

    public async Task<(IReadOnlyList<BeneficiaryConsultationEntity> Items, int TotalCount)> GetPagedAsync(
        Guid facilityId, Guid? visitId, Guid? clinicId, Guid? doctorId,
        int page, int pageSize, CancellationToken ct)
    {
        var query = WithDetails((visitId is null ? Scoped(facilityId) : ScopedByEnrollment(facilityId))
                .AsNoTracking())
            .Where(c => c.IsActive)
            .Where(c => visitId == null || c.VisitId == visitId)
            .Where(c => clinicId == null || c.ClinicId == clinicId)
            .Where(c => doctorId == null || c.DoctorId == doctorId);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(c => c.ConsultationDate)
            .ThenByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<BeneficiaryConsultationEntity>> GetByVisitIdAsync(Guid visitId,
        Guid facilityId, CancellationToken ct) =>
        await WithDetails(ScopedByEnrollment(facilityId).AsNoTracking())
            .Where(c => c.VisitId == visitId && c.IsActive)
            .OrderBy(c => c.ConsultationDate)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<BeneficiaryConsultationEntity>> GetActiveByVisitIdAsync(Guid visitId,
        CancellationToken ct) =>
        await db.BeneficiaryConsultations
            .Where(c => c.VisitId == visitId && c.IsActive)
            .ToListAsync(ct);

    public Task<bool> ExistsAsync(Guid visitId, Guid clinicId, Guid doctorId, Guid? excludeId,
        CancellationToken ct) =>
        db.BeneficiaryConsultations.AnyAsync(c =>
            c.IsActive && c.VisitId == visitId && c.ClinicId == clinicId && c.DoctorId == doctorId &&
            (excludeId == null || c.Id != excludeId), ct);

    public async Task AddAsync(BeneficiaryConsultationEntity consultation, CancellationToken ct) =>
        await db.BeneficiaryConsultations.AddAsync(consultation, ct);

    public async Task<IReadOnlyList<BeneficiaryConsultationDetailEntity>> GetDetailsByConsultationIdAsync(
        Guid consultationId, CancellationToken ct) =>
        await db.BeneficiaryConsultationDetails
            .Where(d => d.BeneficiaryConsultationId == consultationId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<BeneficiaryConsultationDetailEntity>> GetActiveDetailsByVisitIdAsync(
        Guid visitId, CancellationToken ct) =>
        await db.BeneficiaryConsultationDetails
            .Where(d => d.IsActive && db.BeneficiaryConsultations.Any(
                c => c.Id == d.BeneficiaryConsultationId && c.VisitId == visitId))
            .ToListAsync(ct);

    public async Task AddDetailAsync(BeneficiaryConsultationDetailEntity detail, CancellationToken ct) =>
        await db.BeneficiaryConsultationDetails.AddAsync(detail, ct);

    public async Task<IReadOnlyList<BeneficiaryMedicalServiceEntity>> GetMedicalServicesByConsultationIdAsync(
        Guid consultationId, CancellationToken ct) =>
        await db.BeneficiaryMedicalServices
            .Where(m => m.BeneficiaryConsultationId == consultationId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<BeneficiaryMedicalServiceEntity>> GetActiveMedicalServicesByVisitIdAsync(
        Guid visitId, CancellationToken ct) =>
        await db.BeneficiaryMedicalServices
            .Where(m => m.IsActive && db.BeneficiaryConsultations.Any(
                c => c.Id == m.BeneficiaryConsultationId && c.VisitId == visitId))
            .ToListAsync(ct);

    public async Task AddMedicalServiceAsync(BeneficiaryMedicalServiceEntity medicalService, CancellationToken ct) =>
        await db.BeneficiaryMedicalServices.AddAsync(medicalService, ct);

    public async Task<IReadOnlyList<BeneficiaryEwarsEntity>> GetEwarsByConsultationIdAsync(
        Guid consultationId, CancellationToken ct) =>
        await db.BeneficiaryEwars
            .Where(e => e.BeneficiaryConsultationId == consultationId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<BeneficiaryEwarsEntity>> GetActiveEwarsByVisitIdAsync(
        Guid visitId, CancellationToken ct) =>
        await db.BeneficiaryEwars
            .Where(e => e.IsActive && db.BeneficiaryConsultations.Any(
                c => c.Id == e.BeneficiaryConsultationId && c.VisitId == visitId))
            .ToListAsync(ct);

    public async Task AddEwarsAsync(BeneficiaryEwarsEntity ewars, CancellationToken ct) =>
        await db.BeneficiaryEwars.AddAsync(ewars, ct);

    public async Task<IReadOnlyList<BeneficiaryLabTestEntity>> GetLabTestsByConsultationIdAsync(
        Guid consultationId, CancellationToken ct) =>
        await db.BeneficiaryLabTests
            .Where(l => l.BeneficiaryConsultationId == consultationId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<BeneficiaryLabTestEntity>> GetActiveLabTestsByVisitIdAsync(
        Guid visitId, CancellationToken ct) =>
        await db.BeneficiaryLabTests
            .Where(l => l.IsActive && db.BeneficiaryConsultations.Any(
                c => c.Id == l.BeneficiaryConsultationId && c.VisitId == visitId))
            .ToListAsync(ct);

    public async Task AddLabTestAsync(BeneficiaryLabTestEntity labTest, CancellationToken ct) =>
        await db.BeneficiaryLabTests.AddAsync(labTest, ct);

    public async Task<IReadOnlyList<BeneficiaryXRayEntity>> GetXRaysByConsultationIdAsync(
        Guid consultationId, CancellationToken ct) =>
        await db.BeneficiaryXRays
            .Where(x => x.BeneficiaryConsultationId == consultationId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<BeneficiaryXRayEntity>> GetActiveXRaysByVisitIdAsync(
        Guid visitId, CancellationToken ct) =>
        await db.BeneficiaryXRays
            .Where(x => x.IsActive && db.BeneficiaryConsultations.Any(
                c => c.Id == x.BeneficiaryConsultationId && c.VisitId == visitId))
            .ToListAsync(ct);

    public async Task AddXRayAsync(BeneficiaryXRayEntity xRay, CancellationToken ct) =>
        await db.BeneficiaryXRays.AddAsync(xRay, ct);
}
