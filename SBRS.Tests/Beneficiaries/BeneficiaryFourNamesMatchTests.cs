using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SBRS.Application.Features.Beneficiaries.Services;
using SBRS.Domain.Common;
using SBRS.Domain.Entities;
using SBRS.Domain.Enums;
using SBRS.Domain.Interfaces;
using SBRS.Infrastructure.Persistence;
using SBRS.Infrastructure.Persistence.Repositories;
using Xunit;

namespace SBRS.Tests.Beneficiaries;

public class BeneficiaryFourNamesMatchTests
{
    private const string First = "أحمد";
    private const string Father = "محمد";
    private const string Last = "الخطيب";
    private const string Mother = "فاطمة";
    private static readonly DateOnly ExistingBirthDate = new(1990, 5, 10);

    // Case 1: same four names, different birth year and different identity -> Probable (85).
    [Fact]
    public async Task CandidateQuery_ReturnsFourNameMatchWithDifferentBirthYear()
    {
        await using var db = await TestDb.CreateAsync();
        var existing = TestBeneficiaries.Create(First, Father, Last, Mother, ExistingBirthDate);
        await db.SeedAsync(existing);

        var key = BeneficiaryIdentityKey.From(First, Father, Last, Mother, new DateOnly(1985, 1, 1));
        var candidates = await new BeneficiaryRepository(db.Context)
            .GetProbableCandidatesAsync(key, CancellationToken.None);

        Assert.Contains(existing.Id, candidates.Select(x => x.Id));
    }

    // Case 7: alef / diacritic / taa-marbuta spelling variants normalize to the same four names.
    [Fact]
    public async Task CandidateQuery_ReturnsFourNameMatchWithSpellingVariants()
    {
        await using var db = await TestDb.CreateAsync();
        var existing = TestBeneficiaries.Create("آحمد", "مُحَمَّد", Last, "فاطمه", ExistingBirthDate);
        await db.SeedAsync(existing);

        var key = BeneficiaryIdentityKey.From(First, Father, Last, Mother, new DateOnly(1985, 1, 1));
        var candidates = await new BeneficiaryRepository(db.Context)
            .GetProbableCandidatesAsync(key, CancellationToken.None);

        Assert.Contains(existing.Id, candidates.Select(x => x.Id));
    }

    // Case 1 scorer: four equal names + different birth date -> Probable, score 85 (not Exact).
    [Fact]
    public void Scorer_FourNamesDifferentBirthDate_IsProbable85()
    {
        var candidate = TestBeneficiaries.Create(First, Father, Last, Mother, ExistingBirthDate);
        var key = BeneficiaryIdentityKey.From(First, Father, Last, Mother, new DateOnly(1985, 1, 1));

        var match = BeneficiaryMatchScorer.Evaluate(key, false, candidate);

        Assert.Equal(BeneficiaryMatchStatus.Probable, match.Status);
        Assert.Equal(85, match.Score);
    }

    // Case 2: same five fields (incl. birth date) -> still Exact, never downgraded to Probable.
    [Fact]
    public void Scorer_FiveFieldsEqual_IsExact()
    {
        var candidate = TestBeneficiaries.Create(First, Father, Last, Mother, ExistingBirthDate);
        var key = BeneficiaryIdentityKey.From(First, Father, Last, Mother, ExistingBirthDate);

        var match = BeneficiaryMatchScorer.Evaluate(key, false, candidate);

        Assert.Equal(BeneficiaryMatchStatus.Exact, match.Status);
    }

    // Case 3: estimated birth date does not change the four-name result.
    [Fact]
    public void Scorer_FourNamesEstimatedBirthDate_IsProbable()
    {
        var candidate = TestBeneficiaries.Create(First, Father, Last, Mother, ExistingBirthDate);
        var key = BeneficiaryIdentityKey.From(First, Father, Last, Mother, new DateOnly(1985, 1, 1));

        var match = BeneficiaryMatchScorer.Evaluate(key, true, candidate);

        Assert.Equal(BeneficiaryMatchStatus.Probable, match.Status);
        Assert.Equal(85, match.Score);
    }

    // Case 4: a different mother name has only 60 points -> NotFound.
    [Fact]
    public void Scorer_DifferentMotherAndBirthDate_IsNotFound()
    {
        var candidate = TestBeneficiaries.Create(First, Father, Last, "زهراء", ExistingBirthDate);
        var key = BeneficiaryIdentityKey.From(First, Father, Last, Mother, new DateOnly(1985, 1, 1));

        var match = BeneficiaryMatchScorer.Evaluate(key, false, candidate);

        Assert.Equal(BeneficiaryMatchStatus.NotFound, match.Status);
    }

    // Case 5: a merged duplicate resolves to its survivor and is reported against the survivor.
    [Fact]
    public async Task Service_MergedDuplicate_ResolvesToSurvivor()
    {
        var survivor = TestBeneficiaries.Create(First, Father, Last, Mother, ExistingBirthDate);
        var merged = TestBeneficiaries.Create(First, Father, Last, Mother, ExistingBirthDate,
            status: BeneficiaryMatchReviewStatus.PendingReview);
        merged.MergeInto(survivor.Id, Guid.NewGuid());

        var repository = new StubRepository
        {
            ProbableRows = new[] { merged },
            ById = new Dictionary<Guid, BeneficiaryEntity> { [survivor.Id] = survivor }
        };
        var key = BeneficiaryIdentityKey.From(First, Father, Last, Mother, new DateOnly(1985, 1, 1));

        var result = await new BeneficiaryMatchService(repository)
            .FindAsync(key, false, null, CancellationToken.None);

        Assert.Equal(BeneficiaryMatchStatus.Probable, result.Status);
        Assert.Equal(survivor.Id, Assert.Single(result.Matches).Beneficiary.Id);
    }

    // Case 6: a ConfirmedDistinct record stays a candidate, but is not re-flagged for its own pair.
    [Fact]
    public async Task Service_ConfirmedDistinct_StaysCandidateUnlessExcluded()
    {
        var distinct = TestBeneficiaries.Create(First, Father, Last, Mother, ExistingBirthDate,
            status: BeneficiaryMatchReviewStatus.PendingReview);
        distinct.ConfirmNotAMatch(null, Guid.NewGuid());

        var repository = new StubRepository { ProbableRows = new[] { distinct } };
        var service = new BeneficiaryMatchService(repository);
        var key = BeneficiaryIdentityKey.From(First, Father, Last, Mother, new DateOnly(1985, 1, 1));

        var forAnotherBeneficiary = await service.FindAsync(key, false, null, CancellationToken.None);
        Assert.Equal(distinct.Id, Assert.Single(forAnotherBeneficiary.Matches).Beneficiary.Id);

        var samePair = await service.FindAsync(key, false, distinct.Id, CancellationToken.None);
        Assert.Equal(BeneficiaryMatchStatus.NotFound, samePair.Status);
    }

    private sealed class StubRepository : IBeneficiaryRepository
    {
        public IReadOnlyList<BeneficiaryEntity> MatchKeyRows { get; set; } = Array.Empty<BeneficiaryEntity>();
        public IReadOnlyList<BeneficiaryEntity> ProbableRows { get; set; } = Array.Empty<BeneficiaryEntity>();
        public IReadOnlyDictionary<Guid, BeneficiaryEntity> ById { get; set; } =
            new Dictionary<Guid, BeneficiaryEntity>();

        public Task<BeneficiaryEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(ById.TryGetValue(id, out var entity) ? entity : null);

        public Task<IReadOnlyList<BeneficiaryEntity>> GetByMatchKeyAsync(string matchKey,
            CancellationToken cancellationToken) => Task.FromResult(MatchKeyRows);

        public Task<IReadOnlyList<BeneficiaryEntity>> GetProbableCandidatesAsync(BeneficiaryIdentityKey key,
            CancellationToken cancellationToken) => Task.FromResult(ProbableRows);

        public Task<int> GetNextDisambiguatorAsync(string matchKey, CancellationToken ct) => Task.FromResult(0);

        public Task<IReadOnlyList<BeneficiaryEntity>> GetByExactIdentityAsync(
            IReadOnlyCollection<(Guid IdentityTypeId, string Value)> identities, Guid? excludeBeneficiaryId,
            CancellationToken ct) => Task.FromResult<IReadOnlyList<BeneficiaryEntity>>(Array.Empty<BeneficiaryEntity>());

        public Task LockRegistrationFacilityAsync(Guid facilityId, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<int> GetMaxCodeForFacilityAsync(Guid facilityId, CancellationToken ct) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<BeneficiaryEntity>> GetPendingReviewAsync(Guid? facilityId,
            CancellationToken ct) => throw new NotSupportedException();

        public Task<BeneficiaryEntity?> GetByFullCodeAsync(string fullCode, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<(IReadOnlyList<BeneficiaryEntity> Items, int TotalCount)> GetPagedByFacilityAsync(
            Guid facilityId, int page, int pageSize, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task AddAsync(BeneficiaryEntity beneficiary, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<BeneficiaryEntity>> SearchAsync(BeneficiarySearchCriteria criteria, int take,
            CancellationToken cancellationToken) => throw new NotSupportedException();
    }

    private sealed class TestDb : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        private TestDb(SqliteConnection connection, AppDbContext context)
        {
            _connection = connection;
            Context = context;
        }

        public AppDbContext Context { get; }

        public static async Task<TestDb> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=False");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connection)
                .UseSnakeCaseNamingConvention()
                .Options;

            var context = new AppDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return new TestDb(connection, context);
        }

        public async Task SeedAsync(params BeneficiaryEntity[] items)
        {
            Context.Beneficiaries.AddRange(items);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
