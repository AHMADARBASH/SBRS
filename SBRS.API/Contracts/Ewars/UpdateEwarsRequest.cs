namespace SBRS.Contracts.Ewars;

public sealed record UpdateEwarsRequest(Guid Id, string ArName, string EnName, string Code);
