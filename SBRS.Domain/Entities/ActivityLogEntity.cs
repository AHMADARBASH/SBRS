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

    // one session for every date in [StartDate, EndDate] whose day of week is selected.
    // The log must already be staged so its Id is assigned (sessions point at it).
    public IReadOnlyList<ActivityLogSessionEntity> GenerateActivityLogSessions(
        IReadOnlyList<int>? daysOfWeek, bool isOneDay)
    {
        var dates = ResolveActivityLogSessionDates(daysOfWeek, isOneDay);
        return dates.Select(d => new ActivityLogSessionEntity(Id, d, null)).ToList();
    }

    public void ExtendEndDate(DateOnly endDate)
    {
        if (endDate < StartDate)
            throw new DomainException("End date cannot be before the start date.");

        if (endDate > EndDate) EndDate = endDate;
    }

    public void SetEndDate(DateOnly endDate)
    {
        if (endDate < StartDate)
            throw new DomainException("End date cannot be before the start date.");

        EndDate = endDate;
    }

    public void Delete()
    {
        if (!IsActive)
            throw new DomainException("The activity log is already deleted.");

        IsActive = false;
    }

    // Completion is one-way; the system alone decides when a log becomes completed.
    public void Complete() => IsCompleted = true;

    // One-day logs are completed from creation, so completion must not lock participants/attendance for them.
    public bool CanParticipantsChange(bool isOneDay) => IsActive && (!IsCompleted || isOneDay);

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

    private const int MaxSessions = 500;

    private IReadOnlyList<DateOnly> ResolveActivityLogSessionDates(
        IReadOnlyList<int>? daysOfWeek, bool isOneDay)
    {
        if (isOneDay)
        {
            if (EndDate != StartDate)
                throw new DomainException("A one-day activity log must have the same start and end date.");

            return [StartDate];
        }

        if (daysOfWeek is not { Count: > 0 })
            throw new DomainException("At least one day of the week is required.");

        if (daysOfWeek.Distinct().Count() != daysOfWeek.Count)
            throw new DomainException("Days of the week must be distinct.");

        if (daysOfWeek.Any(d => d is < 0 or > 6))
            throw new DomainException("Days of the week must be between 0 and 6.");

        var days = daysOfWeek.ToHashSet();
        var dates = new List<DateOnly>();

        for (var date = StartDate; date <= EndDate; date = date.AddDays(1))
        {
            if (!days.Contains((int)date.DayOfWeek)) continue;

            dates.Add(date);
            if (dates.Count > MaxSessions)
                throw new DomainException($"More than {MaxSessions} sessions cannot be generated.");
        }

        if (dates.Count == 0)
            throw new DomainException("No session date matches the selected days of the week.");

        return dates;
    }
}
