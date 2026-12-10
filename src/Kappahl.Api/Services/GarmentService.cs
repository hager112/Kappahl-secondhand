using Kappahl.Api.Data;
using Kappahl.Api.Dtos;
using Kappahl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kappahl.Api.Services;

public class GarmentService(AppDbContext db)
{
    // Starta en ny inlämning i den inloggades butik
    public async Task<SubmissionResponse> CreateSubmissionAsync(int userId, int storeId)
    {
        var submission = new Submission { StoreId = storeId, RegisteredByUserId = userId };
        db.Submissions.Add(submission);
        await db.SaveChangesAsync();
        return new SubmissionResponse(submission.Id, submission.CreatedAt, []);
    }

    // US-2.1 Registrera plagg på en inlämning.
    // Returnerar null om inlämningen inte finns i användarens butik.
    public async Task<(GarmentResponse? Garment, string? Error)> AddGarmentAsync(
        int submissionId, int storeId, CreateGarmentRequest request)
    {
        var submission = await db.Submissions
            .FirstOrDefaultAsync(s => s.Id == submissionId && s.StoreId == storeId);
        if (submission is null)
            return (null, null);

        var category = await db.Categories.FindAsync(request.CategoryId);
        if (category is null)
            return (null, "Ingen prisregel finns för kategorin, kontakta samordnaren");

        // Prisförslaget sparas på plagget, så att ändrade grundpriser bara gäller nya plagg
        var suggested = PriceService.Suggest(category.BasePrice, request.Condition!.Value);

        var garment = new Garment
        {
            Number = Guid.NewGuid().ToString("N"),   // tillfälligt, byts nedan
            SubmissionId = submission.Id,
            StoreId = storeId,
            CategoryId = category.Id,
            Brand = request.Brand!.Value,
            Size = request.Size.Trim(),
            Condition = request.Condition.Value,
            SuggestedPrice = suggested,
            Price = suggested
        };
        db.Garments.Add(garment);
        await db.SaveChangesAsync();

        // Plaggnummer att skriva på prislappen, t.ex. P1012
        garment.Number = $"P{1000 + garment.Id}";
        await db.SaveChangesAsync();

        garment.Category = category;
        return (ToResponse(garment), null);
    }

    public static GarmentResponse ToResponse(Garment g) => new(
        g.Id, g.Number, g.Brand.ToString(), g.Category?.Name ?? "", g.Size,
        g.Condition.ToString(), g.SuggestedPrice, g.Price, g.PriceComment,
        g.Status.ToString(), g.RegisteredAt, g.SoldAt);
} 