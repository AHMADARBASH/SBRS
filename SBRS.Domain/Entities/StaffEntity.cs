using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class StaffEntity : BaseEntity
{
    private StaffEntity() { }   // EF

    public StaffEntity(Guid facilityId, Guid staffTypeId, string firstName, string lastName,
        string? phoneNumber, DateOnly? birthDate)
    {
        if (facilityId == Guid.Empty) throw new DomainException("Facility is required.");
        if (staffTypeId == Guid.Empty) throw new DomainException("Staff type is required.");

        FacilityId = facilityId;
        StaffTypeId = staffTypeId;
        Set(firstName, lastName, phoneNumber, birthDate);
    }

    public Guid FacilityId { get; private set; }            // immutable
    public Guid StaffTypeId { get; private set; }
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string? PhoneNumber { get; private set; }
    public DateOnly? BirthDate { get; private set; }
    public bool IsActive { get; private set; } = true;

    public StaffTypeEntity StaffType { get; private set; } = default!;
    public FacilityEntity Facility { get; private set; } = default!;

    public void Update(Guid staffTypeId, string firstName, string lastName,
        string? phoneNumber, DateOnly? birthDate)
    {
        if (staffTypeId == Guid.Empty) throw new DomainException("Staff type is required.");

        StaffTypeId = staffTypeId;
        Set(firstName, lastName, phoneNumber, birthDate);
    }

    public void Delete()
    {
        if (!IsActive)
            throw new DomainException("The staff member is already deleted.");

        IsActive = false;
    }

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("The staff member is already active.");

        IsActive = true;
    }

    private void Set(string firstName, string lastName, string? phoneNumber, DateOnly? birthDate)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("First name and last name are required.");

        if (birthDate is { } date && date > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new DomainException("Birth date cannot be in the future.");

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
        BirthDate = birthDate;
    }
}
