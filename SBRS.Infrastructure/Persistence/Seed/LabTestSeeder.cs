using Microsoft.EntityFrameworkCore;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Seed;

public static class LabTestSeeder
{
    private static readonly (string Code, string ArName, string EnName)[] Items =
    [
        ("1", "صفيحات دموية", "Platelets Count"),
        ("10", "التهاب الكبد الوبائي (ج)", "HCV"),
        ("100", "الرصاص", "PB"),
        ("101", "انزيم جاما", "Gamma-GGT"),
        ("103", "بروتينات المصل", "Serum proteins"),
        ("104", "الفوسفور", "Phosphor"),
        ("106", "زراعات جرثومية", "Bacterial cultivation"),
        ("11", "اختبار حمل", "Pregnancy Test"),
        ("12", "تحليل بول", "Urinalysis"),
        ("13", "سكر الدم", "Fasting Glucose"),
        ("14", "البولة الدموية", "Urea"),
        ("15", "الكرياتنين", "Creatinine"),
        ("16", "الحامض البولي", "Uric Acid"),
        ("17", "الكالسيوم الكلي والمتشرد", "Calcium"),
        ("18", "الكولسترول", "Cholesterol"),
        ("19", "ناقل أمين الاسبارتات", "AST"),
        ("2", "سرعة التثفل", "ESR"),
        ("20", "ناقل أمين الألانين", "ALT"),
        ("21", "LDH", "LDH"),
        ("22", "الفوسفاتاز القلوية", "Alkaline Phosphatase"),
        ("23", "الدهون الثلاثية", "Triglycerides"),
        ("24", "تفاعل فيدال", "Widal Test"),
        ("25", "تفاعل رايت", "Wright Test"),
        ("26", "البيليروبين", "Bilirubin"),
        ("27", "البروتين المتفاعــل (C)", "CRP"),
        ("28", "اضداد حالة للدم", "ASLO"),
        ("29", "الأميليز", "Amylase"),
        ("3", "مجموعة الدم R", "Blood Group and Rh"),
        ("30", "العامل الرثواني", "Rheumatoid Factor"),
        ("31", "فحص براز", "Stool Analysis"),
        ("32", "T4", "T4"),
        ("33", "FSH", "FSH"),
        ("34", "الفيريتين", "Ferritin"),
        ("35", "TSH", "TSH"),
        ("36", "LH", "LH"),
        ("37", "PRL", "PRL"),
        ("38", "ألفافيتو بروتين", "AFP"),
        ("39", "BHCG", "BHCG"),
        ("4", "Prothrombin time", "Prothrombin time"),
        ("40", "البومين", "Total Protein or (albumin)"),
        ("41", "زمن النزيف والتخثر", "Bleeding + coagulation time"),
        ("42", "PSA", "PSA"),
        ("43", "HBA1C", "HBA1C"),
        ("44", "Random Glucose", "Random glucose"),
        ("45", "P", "P"),
        ("46", "MG", "MG"),
        ("47", "حديد", "Fe"),
        ("48", "Tibc", "Tibc"),
        ("49", "تحليل سائل منوي", "Semen"),
        ("5", "الخضابة و الرسابة", "Hb"),
        ("50", "لطاخة دموية", "Blood Films"),
        ("51", "Free T4", "Free T4"),
        ("52", "بوتاسيوم", "K"),
        ("53", "رحلان خضاب", "Electrophoresis HB"),
        ("54", "رحلان بروتينات", "Electrophoresis Protiens"),
        ("55", "HDL", "HDL"),
        ("56", "LDL", "LDL"),
        ("57", "حديد", "Fe Iron"),
        ("58", "زمن الترمبوبلاسيتين الجزئي", "PPT"),
        ("59", "T3", "T3"),
        ("6", "الخضابة", "HCT"),
        ("60", "T4", "T3"),
        ("61", "تستستيرون", "Testesteron"),
        ("62", "استراديول", "Estradiol"),
        ("63", "بروجسترون", "Projesteron"),
        ("64", "CEA", "CEA"),
        ("65", "CA125", "CA125"),
        ("66", "CA15-3", "CA 15-3"),
        ("67", "Gopd", "Gopd"),
        ("68", "السعة الرابطة للحديد", "TIB"),
        ("69", "ANA", "ANA"),
        ("7", "RBC", "RBC"),
        ("70", "هرمونات جارات الدرق", "PTH"),
        ("71", "هرمون النمو", "Gh"),
        ("72", "Anti CMV", "Anti CMV"),
        ("73", "Anti Rubella", "Anti Rubella"),
        ("74", "أضداد التوكسو بلاسموز", "Toxo IgM - Iga"),
        ("75", "فيتامين ب 12", "Vit B12"),
        ("76", "فيتامين د", "Vit D"),
        ("77", "أضداد الاندروميزيوم", "Endomysivim"),
        ("78", "DHEA-s", "DHEA-s"),
        ("79", "Cortisol", "Cortisol"),
        ("8", "CBC", "CBC"),
        ("80", "PSA", "PSA"),
        ("81", "خضاب غلوكوزي", "Glgcosylated Hemoglobin"),
        ("82", "CA19-9", "CA19-9"),
        ("83", "HAV-Igm", "HAV-IgM"),
        ("84", "كومبز مباشر", "Direct Combs"),
        ("85", "كومبز غير مباشر", "In Direct Combos"),
        ("86", "فوسفور", "Phosphour"),
        ("87", "ثيروغلوبولين", "phyroglobulin"),
        ("88", "كرياتيناكياز", "CK"),
        ("89", "IgG", "IgG"),
        ("9", "HBs Ag", "HBs Ag"),
        ("90", "IgM", "IgM"),
        ("91", "IgA", "IgA"),
        ("92", "IgE", "IgE"),
        ("93", "سفلس", "TPHA"),
        ("94", "أضداد التوسفوليد", "أضداد التوسفوليد"),
        ("95", "أضداد الذئبة الحمامية", "Anti Lupus"),
        ("96", "بروتين بدل 24 ساعة", "Protienin Urine(24)"),
        ("97", "كرياتينين", "Creatinine"),
        ("98", "تعداد بيض و صيغة", "WBC"),
        ("99", "بيليروبين كلي", "TB")
    ];

    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        var set = db.Set<LabTestEntity>();
        var existingCodes = await set.Select(t => t.Code).ToListAsync(ct);

        var missing = Items
            .Where(i => !existingCodes.Contains(i.Code))
            .Select(i => new LabTestEntity(i.ArName, i.EnName, i.Code))
            .ToList();

        if (missing.Count == 0)
            return;

        set.AddRange(missing);
        await db.SaveChangesAsync(ct);
    }
}