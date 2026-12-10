using Kappahl.Api.Data;
using Kappahl.Api.Dtos;
using Kappahl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kappahl.Api.Services;

public class GarmentService(AppDbContext db)
{
    // Hur mycket personalen får avvika från prisförslaget (US-2.6)
    public const decimal MaxPriceDeviation = 0.20m;

    // Starta en ny inlämning i den inloggades butik
    public async Task<SubmissionResponse> CreateSubmissionAsync(int userId, int storeId)
    {
        var submission = new Submission { StoreId = storeId, RegisteredByUserId = userId };
        db.Submissions.Add(submission);
        await db.SaveChangesAsync();
        return new SubmissionResponse(submission.Id, submission.CreatedAt, []);
    }

    // US-2.7 Visa en inlämning med alla plagg som registrerats på den.
    // Returnerar null om inlämningen inte finns i användarens butik.
    public async Task<SubmissionResponse?> GetSubmissionAsync(int submissionId, int storeId)
    {
        var submission = await db.Submissions
            .Include(s => s.Garments)
            .ThenInclude(g => g.Category)
            .FirstOrDefaultAsync(s => s.Id == submissionId && s.StoreId == storeId);

        if (submission is null)
            return null;

        var garments = submission.Garments
            .OrderBy(g => g.Id)
            .Select(ToResponse)
            .ToList();

        return new SubmissionResponse(submission.Id, submission.CreatedAt, garments);
    }

    // US-2.1 Registrera plagg på en inlämning.
    // Returnerar (null, null) om inlämningen inte finns i användarens butik
    // och (null, felmeddelande) om indata inte följer reglerna.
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

        // US-2.6 Justera pris med motivering
        var (price, comment, error) = ValidatePrice(suggested, request.Price, request.PriceComment);
        if (error is not null)
            return (null, error);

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
            Price = price,
            PriceComment = comment
        };
        db.Garments.Add(garment);
        await db.SaveChangesAsync();

        // Plaggnummer att skriva på prislappen, t.ex. P1012
        garment.Number = $"P{1000 + garment.Id}";
        await db.SaveChangesAsync();

        garment.Category = category;
        return (ToResponse(garment), null);
    }

    // Regler för pris (US-2.6, MB-6):
    // - Inget pris eller samma pris som förslaget: förslaget gäller, motivering behövs inte.
    // - Annat pris: motivering krävs och priset får avvika högst 20 % från förslaget.
    public static (decimal Price, string? Comment, string? Error) ValidatePrice(
        decimal suggested, decimal? requestedPrice, string? requestedComment)
    {
        var comment = string.IsNullOrWhiteSpace(requestedComment) ? null : requestedComment.Trim();

        if (requestedPrice is null || requestedPrice.Value == suggested)
            return (suggested, comment, null);

        if (comment is null)
            return (0, null, "Motivering krävs när priset avviker från prisförslaget");

        var min = Math.Round(suggested * (1 - MaxPriceDeviation), 0, MidpointRounding.AwayFromZero);
        var max = Math.Round(suggested * (1 + MaxPriceDeviation), 0, MidpointRounding.AwayFromZero);
        if (requestedPrice.Value < min || requestedPrice.Value > max)
            return (0, null, $"Priset får avvika högst 20 % från prisförslaget ({min}–{max} kr)");

        return (requestedPrice.Value, comment, null);
    }

    public static GarmentResponse ToResponse(Garment g) => new(
        g.Id, g.Number, g.Brand.ToString(), g.Category?.Name ?? "", g.Size,
        g.Condition.ToString(), g.SuggestedPrice, g.Price, g.PriceComment,
        g.Status.ToString(), g.RegisteredAt, g.SoldAt);
}  