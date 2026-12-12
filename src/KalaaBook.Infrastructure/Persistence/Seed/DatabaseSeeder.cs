using KalaaBook.Domain.Entities;
using KalaaBook.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace KalaaBook.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
    {
        await SeedLocationsAsync(db, ct);
        await SeedCategoriesAsync(db, ct);
        await SeedPlatformSettingsAsync(db, ct);
        await SeedAdminUserAsync(db, ct);
        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedLocationsAsync(AppDbContext db, CancellationToken ct)
    {
        var nadiad = await db.Cities.FirstOrDefaultAsync(c => c.Slug == "nadiad", ct);
        if (nadiad is null)
        {
            nadiad = new City
            {
                NameEn = "Nadiad",
                NameGu = "નડિયાદ",
                StateEn = "Gujarat",
                StateGu = "ગુજરાત",
                Slug = "nadiad",
                DisplayOrder = 1,
                IsActive = true
            };
            db.Cities.Add(nadiad);
        }

        if (!await db.Areas.AnyAsync(a => a.CityId == nadiad.Id, ct))
        {
            var areas = new[]
            {
                new Area { CityId = nadiad.Id, NameEn = "College Road", NameGu = "કોલેજ રોડ", DisplayOrder = 1 },
                new Area { CityId = nadiad.Id, NameEn = "Santram Road", NameGu = "સંતરામ રોડ", DisplayOrder = 2 },
                new Area { CityId = nadiad.Id, NameEn = "Petlad Road", NameGu = "પેટલાદ રોડ", DisplayOrder = 3 },
                new Area { CityId = nadiad.Id, NameEn = "Piplag", NameGu = "પીપળાગ", DisplayOrder = 4 },
                new Area { CityId = nadiad.Id, NameEn = "Uttarsanda Road", NameGu = "ઉત્તરસંડા રોડ", DisplayOrder = 5 }
            };
            db.Areas.AddRange(areas);
        }
    }

    private static async Task SeedCategoriesAsync(AppDbContext db, CancellationToken ct)
    {
        if (await db.ServiceCategories.AnyAsync(ct))
            return;

        var categories = new[]
        {
            new ServiceCategory { NameEn = "Nail", NameGu = "નેઇલ આર્ટ", Slug = "nail", DisplayOrder = 1 },
            new ServiceCategory { NameEn = "Mehendi", NameGu = "મહેંદી", Slug = "mehendi", DisplayOrder = 2 },
            new ServiceCategory { NameEn = "Makeup", NameGu = "મેકઅપ", Slug = "makeup", DisplayOrder = 3 },
            new ServiceCategory { NameEn = "Hair & Salon", NameGu = "હેર અને સલૂન", Slug = "hair-salon", DisplayOrder = 4 },
            new ServiceCategory { NameEn = "Bridal", NameGu = "બ્રાઇડલ", Slug = "bridal", DisplayOrder = 5 }
        };

        db.ServiceCategories.AddRange(categories);
    }

    private static async Task SeedPlatformSettingsAsync(AppDbContext db, CancellationToken ct)
    {
        if (await db.PlatformSettings.AnyAsync(ct))
            return;

        db.PlatformSettings.Add(new PlatformSettings
        {
            BookingFeePaise = 9900,
            GstRateBps = 1800,
            IsFeeInclusiveOfGst = true,
            RequestExpiryHours = 12,
            OtpExpiryMinutes = 5,
            MaxOtpAttempts = 5,
            MaxPortfolioImages = 20,
            SupportPhone = "+919999999999",
            SupportEmail = "support@kalaabook.in"
        });
    }

    private static async Task SeedAdminUserAsync(AppDbContext db, CancellationToken ct)
    {
        const string adminPhone = "+919999999999";
        if (await db.Users.AnyAsync(u => u.PhoneNumber == adminPhone, ct))
            return;

        db.Users.Add(new User
        {
            PhoneNumber = adminPhone,
            FullName = "KalaaBook Admin",
            Email = "admin@kalaabook.in",
            Role = UserRole.Admin,
            PreferredLanguage = "en",
            IsActive = true
        });
    }
}
