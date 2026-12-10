using Kappahl.Api.Data;
using Kappahl.Api.Dtos;
using Kappahl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kappahl.Api.Services;

// Butikens plagg: lista, sök, markera sålt och historik
public class InventoryService(AppDbContext db, TimeProvider time)
{
    // US-2.9 Osålda plagg äldre än så här visas som "Till återvinning"
    public const int RecycleAfterDays = 60;

    public const string TillSalu = "TillSalu";
    public const string Salt = "Salt";
    public const string TillAtervinning = "TillAtervinning";
    public static readonly string[] Statuses = [TillSalu, Salt, TillAtervinning];

    private DateTime Now => time.GetUtcNow().UtcDateTime;

    // US-2.3 och US-2.8 Lista och sök plagg i den egna butiken.
    // Filtret på StoreId gör att ingen kan se en annan butiks plagg (MB-1).
    public async Task<List<GarmentResponse>> GetStoreGarmentsAsync(int storeId, string? search, string? status)
    {
        var query = db.Garments
            .Include(g => g.Category)
            .Where(g => g.StoreId == storeId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(g =>
                g.Number.ToLower().Contains(s) ||
                g.Size.ToLower().Contains(s) ||
                g.Category!.Name.ToLower().Contains(s));
        }

        var garments = await query.OrderByDescending(g => g.RegisteredAt).ToListAsync();
        var result = garments.Select(ToResponse).ToList();

        // Statusen "Till återvinning" räknas fram, därför filtreras den efter hämtningen
        if (!string.IsNullOrWhiteSpace(status))
            result = result.Where(g => g.Status == status).ToList();

        return result;
    }

    // US-2.4 Markera ett plagg som sålt.
    // Returnerar (null, null) om plagget inte finns i användarens butik (MB-4)
    // och (null, felmeddelande) om plagget redan är sålt.
    public async Task<(GarmentResponse? Garment, string? Error)> MarkAsSoldAsync(int garmentId, int storeId, int userId)
    {
        var garment = await db.Garments
            .Include(g => g.Category)
            .FirstOrDefaultAsync(g => g.Id == garmentId && g.StoreId == storeId);

        if (garment is null)
            return (null, null);

        if (garment.Status == GarmentStatus.Salt)
            return (null, "Plagget är redan markerat som sålt");

        garment.Status = GarmentStatus.Salt;
        garment.SoldAt = Now;

        // US-2.10 Spara vem som ändrade och när
        db.Set<ChangeLog>().Add(new ChangeLog
        {
            GarmentId = garment.Id,
            UserId = userId,
            Field = "Status",
            OldValue = TillSalu,
            NewValue = Salt,
            ChangedAt = Now
        });

        await db.SaveChangesAsync();
        return (ToResponse(garment), null);
    }

    // US-2.10 Ändringshistorik för ett plagg i den egna butiken.
    // Returnerar null om plagget inte finns i användarens butik.
    public async Task<List<ChangeLogResponse>?> GetHistoryAsync(int garmentId, int storeId)
    {
        var exists = await db.Garments.AnyAsync(g => g.Id == garmentId && g.StoreId == storeId);
        if (!exists)
            return null;

        var history = await db.Set<ChangeLog>()
            .Where(c => c.GarmentId == garmentId)
            .Join(db.Set<User>(), c => c.UserId, u => u.Id, (c, u) => new { c, u.Name })
            .ToListAsync();

        return history
            .OrderBy(h => h.c.ChangedAt)
            .Select(h => new ChangeLogResponse(h.c.Field, h.c.OldValue, h.c.NewValue, h.Name, h.c.ChangedAt))
            .ToList();
    }

    // Statusen räknas fram: sålt, till återvinning (äldre än 60 dagar) eller till salu
    public GarmentResponse ToResponse(Garment g)
    {
        var status = g.Status == GarmentStatus.Salt ? Salt
            : g.RegisteredAt <= Now.AddDays(-RecycleAfterDays) ? TillAtervinning
            : TillSalu;

        return new GarmentResponse(
            g.Id, g.Number, g.Brand.ToString(), g.Category?.Name ?? "", g.Size,
            g.Condition.ToString(), g.SuggestedPrice, g.Price, g.PriceComment,
            status, g.RegisteredAt, g.SoldAt);
    }
} 