using Kappahl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kappahl.Api.Data;

public static class SeedData
{
    // Påhittat testlösenord för alla testkonton (står i README)
    public const string TestPassword = "Test123!";

    public static async Task SeedAsync(AppDbContext db)
    {
        // Fyll bara på en tom databas
        if (await db.Users.AnyAsync()) return;

        // Butiker
        var nordstan = new Store { Name = "Nordstan", City = "Göteborg" };
        var frolunda = new Store { Name = "Frölunda", City = "Göteborg" };
        var molndal = new Store { Name = "Mölndal", City = "Mölndal" };
        db.Stores.AddRange(nordstan, frolunda, molndal);

        // Kategorier med grundpris
        var ytter = new Category { Name = "Ytterplagg", BasePrice = 100 };
        var overall = new Category { Name = "Overall", BasePrice = 120 };
        var byxor = new Category { Name = "Byxor", BasePrice = 60 };
        var troja = new Category { Name = "Tröja", BasePrice = 50 };
        var klanning = new Category { Name = "Klänning", BasePrice = 70 };
        var body = new Category { Name = "Body", BasePrice = 30 };
        db.Categories.AddRange(ytter, overall, byxor, troja, klanning, body);

        // Användare (lösenordet hashas med BCrypt)
        var hash = BCrypt.Net.BCrypt.HashPassword(TestPassword);
        var amira = new User { Name = "Amira Hassan", Email = "amira@test.se", PasswordHash = hash, Role = Role.Butikspersonal, Store = nordstan };
        var lina = new User { Name = "Lina Ek", Email = "lina@test.se", PasswordHash = hash, Role = Role.Butikspersonal, Store = frolunda };
        var kim = new User { Name = "Kim Lind", Email = "kim@test.se", PasswordHash = hash, Role = Role.Samordnare };
        var ahmed = new User { Name = "Ahmed Ali", Email = "ahmed@test.se", PasswordHash = hash, Role = Role.Admin };
        var elin = new User { Name = "Elin Berg", Email = "elin@test.se", PasswordHash = hash, Role = Role.Butikspersonal, Store = molndal, IsActive = false };
        db.Users.AddRange(amira, lina, kim, ahmed, elin);

        await db.SaveChangesAsync();

        // Inlämningar
        var subNordstan = new Submission { StoreId = nordstan.Id, RegisteredByUserId = amira.Id, CreatedAt = DateTime.UtcNow.AddDays(-70) };
        var subFrolunda = new Submission { StoreId = frolunda.Id, RegisteredByUserId = lina.Id, CreatedAt = DateTime.UtcNow.AddDays(-40) };
        db.Submissions.AddRange(subNordstan, subFrolunda);
        await db.SaveChangesAsync();

        // Plagg: (inlämning, kategori, märke, storlek, skick, dagar sedan, såld efter X dagar)
        var number = 1001;
        Garment G(Submission s, Category c, Brand b, string size, Condition cond, int daysAgo, int? soldAfterDays)
        {
            var factor = cond switch { Condition.A => 1.0m, Condition.B => 0.7m, _ => 0.4m };
            var price = Math.Round(c.BasePrice * factor);
            var registered = DateTime.UtcNow.AddDays(-daysAgo);
            return new Garment
            {
                Number = $"P{number++}",
                SubmissionId = s.Id,
                StoreId = s.StoreId,
                CategoryId = c.Id,
                Brand = b,
                Size = size,
                Condition = cond,
                SuggestedPrice = price,
                Price = price,
                RegisteredAt = registered,
                Status = soldAfterDays.HasValue ? GarmentStatus.Salt : GarmentStatus.TillSalu,
                SoldAt = soldAfterDays.HasValue ? registered.AddDays(soldAfterDays.Value) : null
            };
        }

        db.Garments.AddRange(
            // Nordstan
            G(subNordstan, ytter, Brand.Kappahl, "110", Condition.B, 3, null),
            G(subNordstan, overall, Brand.Newbie, "86", Condition.A, 20, 6),
            G(subNordstan, byxor, Brand.Kappahl, "98", Condition.C, 15, null),
            G(subNordstan, body, Brand.Newbie, "68", Condition.A, 65, null),   // över 60 dagar
            G(subNordstan, troja, Brand.Kappahl, "122", Condition.B, 25, 10),
            G(subNordstan, klanning, Brand.Kappahl, "104", Condition.A, 2, null),
            G(subNordstan, ytter, Brand.Newbie, "92", Condition.A, 28, 4),
            // Frölunda
            G(subFrolunda, byxor, Brand.Kappahl, "116", Condition.B, 35, null),
            G(subFrolunda, troja, Brand.Newbie, "80", Condition.C, 22, null),
            G(subFrolunda, overall, Brand.Kappahl, "98", Condition.B, 18, 12),
            G(subFrolunda, body, Brand.Newbie, "62", Condition.A, 10, null)
        );

        await db.SaveChangesAsync();
    }
}