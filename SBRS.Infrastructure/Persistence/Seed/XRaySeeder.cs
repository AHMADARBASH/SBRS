using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Seed;

public static class XRaySeeder
{
    private static readonly (string Code, string ArName, string EnName)[] Items =
    [
        ("107", "صورة شعاعية", "X ray photo"),
        ("108", "جيوب", "Sinuses"),
        ("109", "جمجمة", "Skull"),
        ("110", "عمود رقبي", "Cervical vertebrae"),
        ("111", "عمود قطني", "Back lumbar"),
        ("112", "عمود ظهري", "Dorsal spine"),
        ("113", "بطن بالوقوف", "Abdomen (standing position)"),
        ("114", "كتف", "Shoulder"),
        ("115", "العضد", "Brachium"),
        ("116", "المرفق", "Elbow"),
        ("117", "الساعد", "Forearm"),
        ("118", "معصم", "Wrist"),
        ("119", "أمشاط اليد", "Metacarpus"),
        ("120", "السلاميات", "Phalanx bone"),
        ("121", "الحوض", "Pelvis"),
        ("122", "مفصل الورك", "Hip joint"),
        ("123", "عظم الفخد", "Thigh bone"),
        ("124", "الركبة", "Knee"),
        ("125", "الساق", "Leg"),
        ("126", "عنق القدم", "Ankle"),
        ("127", "أمشاط القدم", "Instep"),
        ("128", "العقب", "heels"),
        ("129", "الصدر", "Chest"),
        ("130", "صدر جانبية", "Side chest x- ray"),
        ("131", "جهاز بول بسيطة", "Simple urinary system"),
        ("132", "عصعص جانبية", "Side vertebral column"),
        ("133", "انف", "Nose"),
        ("134", "أضلاع", "Ribs"),
        ("135", "بلعوم انفي ( ناميات )", "Nasopharynx"),
        ("136", "مامو غرام ثدي", "Mammogram"),
        ("137", "ايكو بطن", "Belly Eco"),
        ("138", "ايكو ثدي", "Breast Eco"),
        ("139", "ايكو درق", "Thyroid gland Eco"),
        ("140", "تخطيط قلب", "ECG"),
        ("141", "ايكو دوبلر قلب", "Doppler heart echo"),
        ("142", "ايكو دوبلر وريدي", "Doppler Vein echo"),
        ("143", "ايكو دوبلر شرياني", "Doppler Artery echo"),
        ("144", "ايكو دوبلر وريدي و شرياني", "Doppler Artery and vein echo"),
        ("145", "ايكو نسائية", "echo for women"),
        ("146", "بانوراما فكين", "jaws Panorama"),
        ("147", "ايكو للكشف عن أفات كتلية تحت الجلد", "Echo for the detection of lesions in mass under the skin"),
        ("148", "ايكو صفن", "Eco scrotum"),
        ("149", "ايكو عبر اليافوخ", "Eco cross fontanel"),
        ("150", "ايكو ورك", "Eco Hip")
    ];

    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        var set = db.Set<XRayEntity>();
        var existingCodes = await set.Select(x => x.Code).ToListAsync(ct);

        var missing = Items
            .Where(i => !existingCodes.Contains(i.Code))
            .Select(i => new XRayEntity(i.ArName, i.EnName, i.Code))
            .ToList();

        if (missing.Count == 0)
            return;

        set.AddRange(missing);
        await db.SaveChangesAsync(ct);
    }
}