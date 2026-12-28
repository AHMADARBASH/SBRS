using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Seed;

public static class MedicalServiceCategorySeeder
{
    private static readonly (string Code, string ArName, string EnName)[] Categories =
    [
        ("FP",  "تنظيم الأسرة",             "Family Planning"),
        ("PNC", "رعاية ما بعد الولادة",     "Post-Natal Care"),
        ("ORH", "خدمات الصحة الإنجابية الأخرى", "Other RH Services"),
        ("RAS", "الأنشطة والخدمات ذات الصلة",  "Related Activities/Services"),
        ("RH",  "الصحة الإنجابية",          "Reproductive Health"),
        ("GHS", "خدمات الصحة العامة",       "General Health Services")
    ];

    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        var set = db.Set<MedicalServiceCategoryEntity>();
        var existingCodes = await set.Select(c => c.Code).ToListAsync(ct);

        var missing = Categories
            .Where(c => !existingCodes.Contains(c.Code))
            .Select(c => new MedicalServiceCategoryEntity(c.ArName, c.EnName, c.Code))
            .ToList();

        if (missing.Count == 0)
            return;

        set.AddRange(missing);
        await db.SaveChangesAsync(ct);
    }
}