using System.Security.Claims;
using Kappahl.Api.Dtos;
using Kappahl.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kappahl.Api.Controllers;

[ApiController]
[Route("api/garments")]
[Authorize(Roles = "Butikspersonal")]
public class GarmentsController(InventoryService inventory) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private int? StoreId => int.TryParse(User.FindFirstValue("storeId"), out var id) ? id : null;

    // US-2.3, US-2.8 och US-2.9 Butikens plagg, med sökning och statusfilter
    [HttpGet]
    public async Task<ActionResult<List<GarmentResponse>>> GetAll([FromQuery] string? search, [FromQuery] string? status)
    {
        if (StoreId is null) return Forbid();

        if (!string.IsNullOrWhiteSpace(status) && !InventoryService.Statuses.Contains(status))
            return Problem(statusCode: StatusCodes.Status400BadRequest,
                title: "Okänd status. Använd TillSalu, Salt eller TillAtervinning");

        return await inventory.GetStoreGarmentsAsync(StoreId.Value, search, status);
    }

    // US-2.4 Markera plagg som sålt
    [HttpPost("{id:int}/sold")]
    public async Task<ActionResult<GarmentResponse>> MarkAsSold(int id)
    {
        if (StoreId is null) return Forbid();

        var (garment, error) = await inventory.MarkAsSoldAsync(id, StoreId.Value, UserId);

        if (error is not null)
            return Problem(statusCode: StatusCodes.Status409Conflict, title: error);

        // Plagget finns inte, eller tillhör en annan butik
        if (garment is null)
            return NotFound();

        return garment;
    }

    // US-2.10 Ändringshistorik för ett plagg
    [HttpGet("{id:int}/history")]
    public async Task<ActionResult<List<ChangeLogResponse>>> History(int id)
    {
        if (StoreId is null) return Forbid();

        var history = await inventory.GetHistoryAsync(id, StoreId.Value);

        if (history is null)
            return NotFound();

        return history;
    }
} 