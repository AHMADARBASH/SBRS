namespace SBRS.Contracts.StaffTypes;

public sealed record UpdateStaffTypeRequest(string ArName, string EnName, bool IsActive);
