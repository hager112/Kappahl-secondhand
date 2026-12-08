using Kappahl.Api.Data;
using Kappahl.Api.Models;
using Kappahl.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kappahl.Api.Controllers;

[ApiController]
[Route("api/price-suggestion")]
[Authorize(Roles = "Butikspersonal")]
public class PriceController(AppDbContext db) : ControllerBase
{
    // US-2.2 Få prisförslag
    // GET /api/price-suggestion?categoryId=1&condition=B
    [HttpGet]
    public async Task<ActionResult<PriceSuggestionResponse>> Get(int categoryId, Condition condition)
    {
        var category = await db.Categories.FindAsync(categoryId);
        if (category is null)
            return Problem(statusCode: StatusCodes.Status404NotFound,
                title: "Ingen prisregel finns för kategorin, kontakta samordnaren");

        var price = PriceService.Suggest(category.BasePrice, condition);
        return new PriceSuggestionResponse(category.Id, category.Name, category.BasePrice,
            condition.ToString(), PriceService.Factor(condition), price);
    }
}

public record PriceSuggestionResponse(
    int CategoryId,
    string Category, 
    decimal BasePrice,
    string Condition,
    decimal Factor,
    decimal SuggestedPrice);