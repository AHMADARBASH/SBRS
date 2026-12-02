namespace SBRS.Contracts.Staff;

public sealed record UpdateStaffRequest(
    Guid StaffTypeId,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    DateOnly? BirthDate);
