using System.ComponentModel.DataAnnotations;

namespace Kappahl.Api.Dtos;

// En kategori med grundpris och vem som ändrade senast (US-3.1 och US-3.3)
public record CategoryResponse(
    int Id,
    string Name,
    decimal BasePrice,
    string? UpdatedBy,
    DateTime? UpdatedAt);

// Nytt grundpris som samordnaren sparar (US-3.1)
public record UpdateCategoryRequest(
    [Required, Range(1, 10000, ErrorMessage = "Grundpriset måste vara mellan 1 och 10 000 kr")] decimal? BasePrice);

// Sammanställda siffror per butik (US-3.2). Inga enskilda plagg visas.
public record StoreStatsResponse(
    int StoreId,
    string Store,
    int Registered,
    int Sold,
    int SoldWithin30Days,
    decimal SoldWithin30DaysPercent,
    double? AverageDaysToSale,
    bool GoalReached); 