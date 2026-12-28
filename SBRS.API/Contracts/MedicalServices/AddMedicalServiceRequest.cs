namespace SBRS.Contracts.MedicalServices;

public sealed record AddMedicalServiceRequest(string ArName, string EnName, string Code, Guid CategoryId);
