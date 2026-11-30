using SBRS.Domain.Common;
using SBRS.Domain.Entities;
using SBRS.Domain.Enums;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Beneficiaries.Services;

public class BeneficiaryMatchService(IBeneficiaryRepository repository) : IBeneficiaryMatchService
{
    private const int MaxProbableMatches = 10;

    public async Task<BeneficiaryMatchSearchResult> FindAsync(BeneficiaryIdentityKey key,
        bool isBirthDateEstimated, Guid? excludeBeneficiaryId, CancellationToken cancellationToken,
        IReadOnlyCollection<(Guid IdentityTypeId, string Value)>? identities = null)
    {
        var documentRows = identities is { Count: > 0 }
            ? await repository.GetByExactIdentityAsync(identities, excludeBeneficiaryId, cancellationToken)
            : Array.Empty<BeneficiaryEntity>();
        var documentIds = documentRows.Select(b => b.Id).ToHashSet();

        var byKey = await repository.GetByMatchKeyAsync(key.MatchKey, cancellationToken);
        var probableCandidates = await repository.GetProbableCandidatesAsync(key, cancellationToken);

        var rows = new List<BeneficiaryEntity>();
        var seen = new HashSet<Guid>();
        foreach (var row in documentRows.Concat(byKey).Concat(probableCandidates))
            if (seen.Add(row.Id)) rows.Add(row);

        var candidates = new List<BeneficiaryEntity>();
        var documentMatches = new HashSet<Guid>();
        var resolvedIds = new HashSet<Guid>();
        foreach (var row in rows)
        {
            var candidate = row;
            if (candidate.MatchReviewStatus == BeneficiaryMatchReviewStatus.MergedIntoExisting)
            {
                if (candidate.MergedIntoBeneficiaryId is not { } survivorId) continue;
                var survivor = await repository.GetByIdAsync(survivorId, cancellationToken);
                if (survivor is null || survivor.MatchReviewStatus == BeneficiaryMatchReviewStatus.MergedIntoExisting)
                    continue;
                candidate = survivor;
            }

            if (candidate.Id == excludeBeneficiaryId || !resolvedIds.Add(candidate.Id)) continue;

            candidates.Add(candidate);
            if (documentIds.Contains(row.Id)) documentMatches.Add(candidate.Id);
        }

        var matches = candidates
            .Select(c => documentMatches.Contains(c.Id)
                ? BeneficiaryMatchScorer.EvaluateSameIdentity(c)
                : BeneficiaryMatchScorer.Evaluate(key, isBirthDateEstimated, c))
            .ToList();

        var exact = matches.Where(m => m.Status == BeneficiaryMatchStatus.Exact).ToList();
        if (exact.Count > 0)
            return new BeneficiaryMatchSearchResult(BeneficiaryMatchStatus.Exact, exact);

        var probable = matches
            .Where(m => m.Status == BeneficiaryMatchStatus.Probable)
            .OrderByDescending(m => m.Score)
            .Take(MaxProbableMatches)
            .ToList();

        return probable.Count > 0
            ? new BeneficiaryMatchSearchResult(BeneficiaryMatchStatus.Probable, probable)
            : BeneficiaryMatchSearchResult.NotFound;
    }
}
