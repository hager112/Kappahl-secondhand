using Kappahl.Api.Data;
using Kappahl.Api.Dtos;
using Kappahl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kappahl.Api.Services;

// Grundpriser per kategori (US-3.1 och US-3.3)
public class CategoryService(AppDbContext db, TimeProvider time)
{
    // Alla kategorier med grundpris och vem som ändrade senast
    public async Task<List<CategoryResponse>> GetAllAsync()
    {
        var categories = await db.Categories.OrderBy(c => c.Id).ToListAsync();

        var userIds = categories
            .Where(c => c.UpdatedByUserId != null)
            .Select(c => c.UpdatedByUserId!.Value)
            .Distinct()
            .ToList();

        var names = await db.Set<User>()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Name);

        return categories.Select(c => ToResponse(c, names)).ToList();
    }

    // Samordnaren ändrar grundpriset. Nya prisförslag använder det nya priset,
    // redan registrerade plagg behåller sitt sparade pris.
    // Returnerar null om kategorin inte finns.
    public async Task<CategoryResponse?> UpdateBasePriceAsync(int id, decimal basePrice, int userId)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null)
            return null;

        category.BasePrice = basePrice;
        category.UpdatedByUserId = userId;
        category.UpdatedAt = time.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync();

        var name = await db.Set<User>()
            .Where(u => u.Id == userId)
            .Select(u => u.Name)
            .FirstOrDefaultAsync();

        return new CategoryResponse(category.Id, category.Name, category.BasePrice, name, category.UpdatedAt);
    }

    private static CategoryResponse ToResponse(Category c, Dictionary<int, string> names)
    {
        string? updatedBy = c.UpdatedByUserId is int id && names.TryGetValue(id, out var name) ? name : null;
        return new CategoryResponse(c.Id, c.Name, c.BasePrice, updatedBy, c.UpdatedAt);
    }
} 