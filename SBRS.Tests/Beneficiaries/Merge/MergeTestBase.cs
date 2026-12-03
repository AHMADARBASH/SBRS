using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SBRS.Application.Features.Beneficiaries.Commands;
using SBRS.Application.Features.Beneficiaries.Services;
using SBRS.Infrastructure.Persistence;
using SBRS.Infrastructure.Persistence.Repositories;
using SBRS.Infrastructure.Persistence.Services;
using Xunit;

namespace SBRS.Tests.Beneficiaries.Merge;

public abstract class MergeTestBase : IAsyncLifetime
{
    private readonly PostgresDatabaseFixture _fixture;

    protected MergeTestBase(PostgresDatabaseFixture fixture) => _fixture = fixture;

    protected AppDbContext Db { get; private set; } = default!;
    protected MergeTestSeed Seed { get; private set; } = default!;
    protected Guid UserId { get; } = Guid.NewGuid();

    public async Task InitializeAsync()
    {
        Db = _fixture.CreateContext();
        await ResetDataAsync(Db);
        Seed = await MergeTestSeed.CreateAsync(Db);
    }

    public async Task DisposeAsync() => await Db.DisposeAsync();

    protected BeneficiaryMergeService CreateMergeService() =>
        new(Db, Db, NullLogger<BeneficiaryMergeService>.Instance);

    protected ConfirmBeneficiarySameCommandHandler CreateConfirmSameHandler(Guid facilityId,
        bool systemAdmin = false)
    {
        var repository = new BeneficiaryRepository(Db);
        var identities = new BeneficiaryIdentityRepository(Db);
        var matchService = new BeneficiaryMatchService(repository);
        var currentUser = new FakeCurrentUser
        {
            UserId = UserId,
            FacilityId = facilityId,
            IsSystemAdmin = systemAdmin
        };

        return new ConfirmBeneficiarySameCommandHandler(repository, identities, matchService,
            currentUser, CreateMergeService());
    }

    protected async Task SaveAsync(params object[] entities)
    {
        Db.AddRange(entities);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
    }

    protected async Task UpdateAsync(params object[] entities)
    {
        Db.UpdateRange(entities);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
    }

    private static async Task ResetDataAsync(AppDbContext db)
    {
        await db.Database.OpenConnectionAsync();
        try
        {
            var connection = db.Database.GetDbConnection();
            var tables = new List<string>();

            await using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT table_name FROM information_schema.tables " +
                    "WHERE table_schema = 'public' AND table_type = 'BASE TABLE' " +
                    "AND table_name <> '__EFMigrationsHistory'";
                await using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                    tables.Add(reader.GetString(0));
            }

            if (tables.Count == 0) return;

            await using var truncate = connection.CreateCommand();
            truncate.CommandText =
                "TRUNCATE TABLE " +
                string.Join(", ", tables.Select(t => $"\"{t}\"")) +
                " RESTART IDENTITY CASCADE";
            await truncate.ExecuteNonQueryAsync();
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }

        db.ChangeTracker.Clear();
    }
}
