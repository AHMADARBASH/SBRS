namespace SBRS.Contracts.MedicalServices;

public sealed record UpdateMedicalServiceRequest(Guid Id, string ArName, string EnName, string Code, Guid CategoryId);
