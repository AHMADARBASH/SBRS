namespace SBRS.Application.Common.DTOs;

/// <summary>
/// Compact sector reference embedded inside other responses (facilities...).
/// The facility category is derived through the sector; it is not stored on the facility.
/// </summary>
public sealed record SectorSummaryDto(
    Guid Id,
    string Code,
    string ArName,
    string EnName);
