using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SBRS.Domain.Entities;
using SBRS.Infrastructure.Persistence;

namespace SBRS.Infrastructure.Persistence.Seed;

/// <summary>
/// Nationalities from the local seed_nationalities.sql asset, now part of the system.
/// Rows are matched by English name: missing ones are inserted, and an existing row is
/// refreshed when its Arabic name or display index differs. Nothing is ever deleted.
/// </summary>
public class NationalitySeeder(AppDbContext db, ILogger<NationalitySeeder> logger)
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
        var existing = (await db.Nationalities.ToListAsync(ct))
            .ToDictionary(n => n.EnName, StringComparer.OrdinalIgnoreCase);

        var inserted = 0;
        var updated = 0;
        foreach (var row in NationalitySeed.Rows)
        {
            if (!existing.TryGetValue(row.EnName, out var entity))
            {
                db.Nationalities.Add(new NationalityEntity(row.ArName, row.EnName, row.DisplayIndex));
                existing.Add(row.EnName, null!);
                inserted++;
                continue;
            }

            if (entity.ArName == row.ArName && entity.DisplayIndex == row.DisplayIndex)
                continue;

            entity.Update(row.ArName, row.EnName);
            entity.SetDisplayIndex(row.DisplayIndex);
            updated++;
        }

        if (inserted > 0 || updated > 0)
            await db.SaveChangesAsync(ct);

        logger.LogInformation("Reference data {Entity}: {Inserted} inserted, {Updated} updated of {Total} defined rows.",
            nameof(NationalityEntity), inserted, updated, NationalitySeed.Rows.Count);
    }
}

public sealed record NationalitySeedRow(string EnName, string ArName, int DisplayIndex);

public static class NationalitySeed
{
    public static readonly IReadOnlyList<NationalitySeedRow> Rows =
    [
        new("Afghan", "أفغاني", 6),
        new("Albanian", "ألباني", 7),
        new("Algerian", "جزائري", 8),
        new("American", "أمريكي", 9),
        new("Andorran", "أندوري", 10),
        new("Angolan", "أنغولي", 11),
        new("Antiguan and Barbudan", "من أنتيغوا وبربودا", 12),
        new("Argentine", "أرجنتيني", 13),
        new("Armenian", "أرميني", 14),
        new("Australian", "أسترالي", 15),
        new("Austrian", "نمساوي", 16),
        new("Azerbaijani", "أذربيجاني", 17),
        new("Bahamian", "باهامي", 18),
        new("Bahraini", "بحريني", 19),
        new("Bangladeshi", "بنغلاديشي", 20),
        new("Barbadian", "بربادوسي", 21),
        new("Belarusian", "بيلاروسي", 22),
        new("Belgian", "بلجيكي", 23),
        new("Belizean", "بليزي", 24),
        new("Beninese", "بنيني", 25),
        new("Bhutanese", "بوتاني", 26),
        new("Bolivian", "بوليفي", 27),
        new("Bosnian", "بوسني", 28),
        new("Botswanan", "بوتسواني", 29),
        new("Brazilian", "برازيلي", 30),
        new("British", "بريطاني", 31),
        new("Bruneian", "بروني", 32),
        new("Bulgarian", "بلغاري", 33),
        new("Burkinabe", "بوركينابي", 34),
        new("Burundian", "بوروندي", 35),
        new("Cabo Verdean", "كابو فيردي", 36),
        new("Cambodian", "كمبودي", 37),
        new("Cameroonian", "كاميروني", 38),
        new("Canadian", "كندي", 39),
        new("Central African", "من أفريقيا الوسطى", 40),
        new("Chadian", "تشادي", 41),
        new("Chilean", "تشيلي", 42),
        new("Chinese", "صيني", 43),
        new("Colombian", "كولومبي", 44),
        new("Comorian", "قمري", 45),
        new("Congolese (Democratic Republic of the Congo)", "كونغولي (جمهورية الكونغو الديمقراطية)", 46),
        new("Congolese (Republic of the Congo)", "كونغولي (جمهورية الكونغو)", 47),
        new("Costa Rican", "كوستاريكي", 48),
        new("Croatian", "كرواتي", 49),
        new("Cuban", "كوبي", 50),
        new("Cypriot", "قبرصي", 51),
        new("Czech", "تشيكي", 52),
        new("Danish", "دنماركي", 53),
        new("Djiboutian", "جيبوتي", 54),
        new("Dominican (Dominica)", "دومينيكي", 55),
        new("Dominican (Dominican Republic)", "دومينيكاني", 56),
        new("Dutch", "هولندي", 57),
        new("Ecuadorian", "إكوادوري", 58),
        new("Egyptian", "مصري", 59),
        new("Emirati", "إماراتي", 60),
        new("Equatorial Guinean", "غيني استوائي", 61),
        new("Eritrean", "إريتري", 62),
        new("Estonian", "إستوني", 63),
        new("Ethiopian", "إثيوبي", 64),
        new("Fijian", "فيجي", 65),
        new("Filipino", "فلبيني", 66),
        new("Finnish", "فنلندي", 67),
        new("French", "فرنسي", 68),
        new("Gabonese", "غابوني", 69),
        new("Gambian", "غامبي", 70),
        new("Georgian", "جورجي", 71),
        new("German", "ألماني", 72),
        new("Ghanaian", "غاني", 73),
        new("Greek", "يوناني", 74),
        new("Grenadian", "غرينادي", 75),
        new("Guatemalan", "غواتيمالي", 76),
        new("Guinea-Bissauan", "غيني بيساوي", 77),
        new("Guinean", "غيني", 78),
        new("Guyanese", "غياني", 79),
        new("Haitian", "هايتي", 80),
        new("Honduran", "هندوراسي", 81),
        new("Hungarian", "مجري", 82),
        new("I-Kiribati", "كيريباتي", 83),
        new("Icelandic", "آيسلندي", 84),
        new("Indian", "هندي", 85),
        new("Indonesian", "إندونيسي", 86),
        new("Iranian", "إيراني", 87),
        new("Iraqi", "عراقي", 5),
        new("Irish", "أيرلندي", 88),
        new("Israeli", "إسرائيلي", 89),
        new("Italian", "إيطالي", 90),
        new("Ivorian", "إيفواري", 91),
        new("Jamaican", "جامايكي", 92),
        new("Japanese", "ياباني", 93),
        new("Jordanian", "أردني", 4),
        new("Kazakh", "كازاخستاني", 94),
        new("Kenyan", "كيني", 95),
        new("Kittitian and Nevisian", "من سانت كيتس ونيفيس", 96),
        new("Kosovar", "كوسوفي", 97),
        new("Kuwaiti", "كويتي", 98),
        new("Kyrgyz", "قيرغيزي", 99),
        new("Lao", "لاوسي", 100),
        new("Latvian", "لاتفي", 101),
        new("Lebanese", "لبناني", 3),
        new("Liberian", "ليبيري", 102),
        new("Libyan", "ليبي", 103),
        new("Liechtensteiner", "ليختنشتايني", 104),
        new("Lithuanian", "ليتواني", 105),
        new("Luxembourger", "لوكسمبورغي", 106),
        new("Malagasy", "مدغشقري", 107),
        new("Malawian", "مالاوي", 108),
        new("Malaysian", "ماليزي", 109),
        new("Maldivian", "مالديفي", 110),
        new("Malian", "مالي", 111),
        new("Maltese", "مالطي", 112),
        new("Marshallese", "مارشالي", 113),
        new("Mauritanian", "موريتاني", 114),
        new("Mauritian", "موريشيوسي", 115),
        new("Mexican", "مكسيكي", 116),
        new("Micronesian", "ميكرونيزي", 117),
        new("Moldovan", "مولدوفي", 118),
        new("Monegasque", "موناكي", 119),
        new("Mongolian", "منغولي", 120),
        new("Montenegrin", "مونتينيغري", 121),
        new("Moroccan", "مغربي", 122),
        new("Mosotho", "ليسوتي", 123),
        new("Mozambican", "موزمبيقي", 124),
        new("Myanmar (Burmese)", "ميانماري", 125),
        new("Namibian", "ناميبي", 126),
        new("Nauruan", "ناوروي", 127),
        new("Nepalese", "نيبالي", 128),
        new("New Zealander", "نيوزيلندي", 129),
        new("Nicaraguan", "نيكاراغوي", 130),
        new("Nigerian", "نيجيري", 131),
        new("Nigerien", "نيجري", 132),
        new("North Korean", "كوري شمالي", 133),
        new("North Macedonian", "مقدوني شمالي", 134),
        new("Norwegian", "نرويجي", 135),
        new("Omani", "عماني", 136),
        new("Pakistani", "باكستاني", 137),
        new("Palauan", "بالاوي", 138),
        new("Palestinian", "فلسطيني", 2),
        new("Panamanian", "بنمي", 139),
        new("Papua New Guinean", "من بابوا غينيا الجديدة", 140),
        new("Paraguayan", "باراغواياني", 141),
        new("Peruvian", "بيروفي", 142),
        new("Polish", "بولندي", 143),
        new("Portuguese", "برتغالي", 144),
        new("Qatari", "قطري", 145),
        new("Romanian", "روماني", 146),
        new("Russian", "روسي", 147),
        new("Rwandan", "رواندي", 148),
        new("Saint Lucian", "من سانت لوسيا", 149),
        new("Salvadoran", "سلفادوري", 150),
        new("Sammarinese", "سان ماريني", 151),
        new("Samoan", "ساموي", 152),
        new("Sao Tomean", "من ساو تومي وبرينسيبي", 153),
        new("Saudi", "سعودي", 154),
        new("Senegalese", "سنغالي", 155),
        new("Serbian", "صربي", 156),
        new("Seychellois", "سيشلي", 157),
        new("Sierra Leonean", "سيراليوني", 158),
        new("Singaporean", "سنغافوري", 159),
        new("Slovak", "سلوفاكي", 160),
        new("Slovenian", "سلوفيني", 161),
        new("Solomon Islander", "من جزر سليمان", 162),
        new("Somali", "صومالي", 163),
        new("South African", "جنوب أفريقي", 164),
        new("South Korean", "كوري جنوبي", 165),
        new("South Sudanese", "جنوب سوداني", 166),
        new("Spanish", "إسباني", 167),
        new("Sri Lankan", "سريلانكي", 168),
        new("Stateless", "عديم الجنسية", 169),
        new("Sudanese", "سوداني", 170),
        new("Surinamese", "سورينامي", 171),
        new("Swazi (Eswatini)", "إسواتيني", 172),
        new("Swedish", "سويدي", 173),
        new("Swiss", "سويسري", 174),
        new("Syrian", "سوري", 1),
        new("Taiwanese", "تايواني", 175),
        new("Tajik", "طاجيكي", 176),
        new("Tanzanian", "تنزاني", 177),
        new("Thai", "تايلندي", 178),
        new("Timorese (Timor-Leste)", "تيموري", 179),
        new("Togolese", "توغولي", 180),
        new("Tongan", "تونغي", 181),
        new("Trinidadian and Tobagonian", "من ترينيداد وتوباغو", 182),
        new("Tunisian", "تونسي", 183),
        new("Turkish", "تركي", 184),
        new("Turkmen", "تركماني", 185),
        new("Tuvaluan", "توفالي", 186),
        new("Ugandan", "أوغندي", 187),
        new("Ukrainian", "أوكراني", 188),
        new("Uruguayan", "أوروغوياني", 189),
        new("Uzbek", "أوزبكي", 190),
        new("Vanuatuan", "فانواتي", 191),
        new("Vatican (Holy See)", "فاتيكاني", 192),
        new("Venezuelan", "فنزويلي", 193),
        new("Vietnamese", "فيتنامي", 194),
        new("Vincentian", "من سانت فنسنت والغرينادين", 195),
        new("Yemeni", "يمني", 196),
        new("Zambian", "زامبي", 197),
        new("Zimbabwean", "زيمبابوي", 198),
    ];
}