using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Seed;

public static class EwarsSeeder
{
    private static readonly (string Code, string ArName, string EnName)[] Items =
    [
        ("HB",   "التهاب الكبد B", "Hepatitis B"),
        ("B",    "حمى مالطية", "Brucellosis"),
        ("I",    "القوباء", "Impetigo"),
        ("HC",   "التهاب الكبد C", "Hepatitis C"),
        ("BD",   "اسهال مدمى (شيغللا مشتبهة)", "Acute bloody diarrhea (suspected shigellosis)"),
        ("AD",   "اسهال حاد", "Acute diarrhea"),
        ("C",    "جدري الماء", "Chickenpox"),
        ("ADW",  "اسهال مائي حاد (كوليرا مشتبهة)", "Acute Watery diarrhea (suspected cholera)"),
        ("S",    "الجرب", "Scabies"),
        ("SMN",  "التهاب سحايا مشتبهة", "Suspected Meningitis"),
        ("SARI", "الإنتان التنفسي الحاد الوخيم (خاص بالمشافي)", "Severe Acute Respiratory Infection (For Hospitals only)"),
        ("L",    "القمل", "Lice"),
        ("ODs",  "أمراض أخرى", "Other Diseases"),
        ("TF",   "حمى تيفية", "Typhoid fever"),
        ("AJS",  "متلازمة يرقانية حادة (التهاب كبد مشتبه)", "Acute Jaundice Syndrome (suspected hepatitis)"),
        ("SM",   "حصبة مشتبهة", "Suspected Measles"),
        ("AFP",  "شلل رخو حاد", "Acute Flaccid Paralysis (Suspected Poliomyelitis)"),
        ("ILI",  "المرض شبيه الإنفلونزا", "Influenza Like Illness")
    ];

    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        var set = db.Set<EwarsEntity>();
        var existingCodes = await set.Select(e => e.Code).ToListAsync(ct);

        var missing = Items
            .Where(i => !existingCodes.Contains(i.Code))
            .Select(i => new EwarsEntity(i.ArName, i.EnName, i.Code))
            .ToList();

        if (missing.Count == 0)
            return;

        set.AddRange(missing);
        await db.SaveChangesAsync(ct);
    }
}