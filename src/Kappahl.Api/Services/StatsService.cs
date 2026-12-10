using Kappahl.Api.Data;
using Kappahl.Api.Dtos;
using Kappahl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kappahl.Api.Services;

// Översikt per butik för samordnaren (US-3.2).
// Bara sammanställda siffror lämnas ut, aldrig enskilda plagg.
public class StatsService(AppDbContext db)
{
    // Kundens mål: minst 50 % av plaggen ska säljas inom 30 dagar
    public const int GoalDays = 30;
    public const decimal GoalPercent = 50m;

    public async Task<List<StoreStatsResponse>> GetStoreStatsAsync()
    {
        var stores = await db.Set<Store>().OrderBy(s => s.Name).ToListAsync();

        // Bara de fält som behövs för siffrorna hämtas
        var garments = await db.Garments
            .Select(g => new { g.StoreId, g.RegisteredAt, g.SoldAt })
            .ToListAsync();

        return stores.Select(store =>
        {
            var own = garments.Where(g => g.StoreId == store.Id).ToList();
            var sold = own.Where(g => g.SoldAt != null).ToList();

            var soldWithinGoal = sold.Count(g => (g.SoldAt!.Value - g.RegisteredAt).TotalDays <= GoalDays);

            var percent = own.Count == 0
                ? 0m
                : Math.Round(soldWithinGoal * 100m / own.Count, 1);

            double? averageDays = sold.Count == 0
                ? null
                : Math.Round(sold.Average(g => (g.SoldAt!.Value - g.RegisteredAt).TotalDays), 1);

            return new StoreStatsResponse(
                store.Id,
                store.Name,
                own.Count,
                sold.Count,
                soldWithinGoal,
                percent,
                averageDays,
                percent >= GoalPercent);
        }).ToList();
    }
} 