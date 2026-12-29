namespace SBRS.Contracts.XRays;

public sealed record UpdateXRayRequest(Guid Id, string ArName, string EnName, string Code);
