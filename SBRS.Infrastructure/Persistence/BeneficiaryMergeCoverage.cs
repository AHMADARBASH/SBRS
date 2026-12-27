using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence;

public static class BeneficiaryMergeCoverage
{
    public static IReadOnlySet<string> CoveredTables { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "beneficiaries",
        "visits",
        "facility_beneficiaries",
        "beneficiary_identities",
        "beneficiary_profiles",
        "beneficiary_disabilities",
        "beneficiary_chronic_diseases",
        "activity_log_subscribers",
        "beneficiary_groups"
    };

    public static IReadOnlyList<BeneficiaryForeignKey> FindUncoveredForeignKeys(IModel model)
    {
        var uncovered = new List<BeneficiaryForeignKey>();

        foreach (var entityType in model.GetEntityTypes())
        {
            foreach (var foreignKey in entityType.GetForeignKeys())
            {
                if (foreignKey.PrincipalEntityType.ClrType != typeof(BeneficiaryEntity))
                    continue;

                var table = foreignKey.DeclaringEntityType.GetTableName();
                if (table is null || CoveredTables.Contains(table))
                    continue;

                uncovered.Add(new BeneficiaryForeignKey(table, foreignKey.GetConstraintName() ?? string.Empty));
            }
        }

        return uncovered;
    }

    public static void LogUncovered(IModel model, ILogger logger)
    {
        try
        {
            foreach (var foreignKey in FindUncoveredForeignKeys(model))
            {
                logger.LogWarning(
                    "Beneficiary merge coverage is missing for table {Table} (foreign key {ForeignKey}); rows may be left behind when beneficiaries are merged.",
                    foreignKey.Table, foreignKey.ForeignKey);
            }
        }
        catch (Exception ex)
        {
            // A diagnostic check must never prevent the application from starting.
            logger.LogWarning(ex, "The beneficiary merge coverage check could not run.");
        }
    }
}

public sealed record BeneficiaryForeignKey(string Table, string ForeignKey);
