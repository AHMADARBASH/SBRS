using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityLogEntity : BaseEntity
{
    private ActivityLogEntity() { }   // EF

    public ActivityLogEntity(Guid activityId, Guid facilityId, DateOnly startDate, DateOnly endDate,
        bool isCompleted, string? details)
    {
        if (activityId == Guid.Empty) throw new DomainException("Activity is required.");
        if (facilityId == Guid.Empty) throw new DomainException("Facility is required.");

        ActivityId = activityId;
        FacilityId = facilityId;
        Set(startDate, endDate, isCompleted, details);
    }

    public Guid ActivityId { get; private set; }            // immutable
    public Guid FacilityId { get; private set; }            // immutable
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public bool IsCompleted { get; private set; }
    public string? Details { get; private set; }
    public bool IsActive { get; private set; } = true;

    // computed, not persisted (same day = 0)
    public int Duration => EndDate.DayNumber - StartDate.DayNumber;

    public ActivityEntity Activity { get; private set; } = default!;
    public FacilityEntity Facility { get; private set; } = default!;

    public void Update(DateOnly startDate, DateOnly endDate, bool isCompleted, string? details) =>
        Set(startDate, endDate, isCompleted, details);

    public void Delete()
    {
        if (!IsActive)
            throw new DomainException("The activity log is already deleted.");

        IsActive = false;
    }

    private void Set(DateOnly startDate, DateOnly endDate, bool isCompleted, string? details)
    {
        if (startDate == default) throw new DomainException("Start date is required.");
        if (endDate == default) throw new DomainException("End date is required.");
        if (endDate < startDate) throw new DomainException("End date cannot be before the start date.");

        StartDate = startDate;
        EndDate = endDate;
        IsCompleted = isCompleted;
        Details = string.IsNullOrWhiteSpace(details) ? null : details.Trim();
    }
}
