using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class ActivityLogSessionEntity : BaseEntity
{
    private ActivityLogSessionEntity() { }   // EF

    public ActivityLogSessionEntity(Guid activityLogId, DateOnly date, string? note)
    {
        if (activityLogId == Guid.Empty) throw new DomainException("Activity log is required.");
        if (date == default) throw new DomainException("Session date is required.");

        ActivityLogId = activityLogId;
        Date = date;
        SetNote(note);
    }

    public Guid ActivityLogId { get; private set; }            // immutable
    public DateOnly Date { get; private set; }
    public bool IsCompleted { get; private set; }
    public string? Note { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ActivityLogEntity ActivityLog { get; private set; } = default!;

    public void ChangeDate(DateOnly date)
    {
        if (date == default) throw new DomainException("Session date is required.");

        Date = date;
    }

    public void Complete(string? note)
    {
        if (IsCompleted)
            throw new DomainException("The session is already completed.");

        IsCompleted = true;
        if (note is not null) SetNote(note);
    }

    public void Delete()
    {
        if (!IsActive)
            throw new DomainException("The session is already deleted.");

        if (IsCompleted)
            throw new DomainException("A completed session cannot be deleted.");

        IsActive = false;
    }

    private void SetNote(string? note) =>
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
}
