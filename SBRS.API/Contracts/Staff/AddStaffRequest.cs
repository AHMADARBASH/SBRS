namespace SBRS.Contracts.Staff;

public sealed record AddStaffRequest(
    Guid StaffTypeId,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    DateOnly? BirthDate);
