using System.ComponentModel.DataAnnotations;
using Kappahl.Api.Models;

namespace Kappahl.Api.Dtos;

// Det som skickas in när ett plagg registreras (US-2.1).
// Price och PriceComment används bara om personalen justerar priset (US-2.6).
public record CreateGarmentRequest(
    [Required] Brand? Brand,
    [Required, Range(1, int.MaxValue, ErrorMessage = "Kategori måste väljas")] int CategoryId,
    [Required, StringLength(10, MinimumLength = 1)] string Size,
    [Required] Condition? Condition,
    [Range(0, 100000)] decimal? Price = null,
    [StringLength(200)] string? PriceComment = null);

// Ett plagg som det visas i appen
public record GarmentResponse(
    int Id,
    string Number,
    string Brand,
    string Category,
    string Size,
    string Condition,
    decimal SuggestedPrice,
    decimal Price,
    string? PriceComment,
    string Status,
    DateTime RegisteredAt,
    DateTime? SoldAt);

// En inlämning med alla plagg som registrerats på den
public record SubmissionResponse(
    int Id,
    DateTime CreatedAt,
    List<GarmentResponse> Garments); 