using System.Security.Claims;
using Kappahl.Api.Dtos;
using Kappahl.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kappahl.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(CategoryService categories) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Kategorier med grundpris. Butikspersonalen behöver dem i formuläret "Ny inlämning".
    [HttpGet]
    [Authorize(Roles = "Butikspersonal,Samordnare")]
    public async Task<List<CategoryResponse>> GetAll() => await categories.GetAllAsync();

    // US-3.1 Sätta grundpris. Bara samordnaren får ändra (MB-2).
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Samordnare")]
    public async Task<ActionResult<CategoryResponse>> Update(int id, UpdateCategoryRequest request)
    {
        var category = await categories.UpdateBasePriceAsync(id, request.BasePrice!.Value, UserId);

        if (category is null)
            return NotFound();

        return category;
    }
} 