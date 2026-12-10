using System.Security.Claims;
using Kappahl.Api.Dtos;
using Kappahl.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kappahl.Api.Controllers;

[ApiController]
[Route("api/submissions")]
[Authorize(Roles = "Butikspersonal")]
public class SubmissionsController(GarmentService garments) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private int? StoreId => int.TryParse(User.FindFirstValue("storeId"), out var id) ? id : null;

    // Starta en inlämning (en påse från kunden)
    [HttpPost]
    public async Task<ActionResult<SubmissionResponse>> Create()
    {
        if (StoreId is null) return Forbid();
        var submission = await garments.CreateSubmissionAsync(UserId, StoreId.Value);
        return Created($"/api/submissions/{submission.Id}", submission);
    }

    // US-2.7 Visa inlämningen med alla plagg ("Den här inlämningen")
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SubmissionResponse>> Get(int id)
    {
        if (StoreId is null) return Forbid();

        var submission = await garments.GetSubmissionAsync(id, StoreId.Value);

        // Inlämningen finns inte, eller tillhör en annan butik
        if (submission is null)
            return NotFound();

        return submission;
    }

    // US-2.1 och US-2.6 Registrera plagg på inlämningen, med valfritt justerat pris
    [HttpPost("{id:int}/garments")]
    public async Task<ActionResult<GarmentResponse>> AddGarment(int id, CreateGarmentRequest request)
    {
        if (StoreId is null) return Forbid();

        var (garment, error) = await garments.AddGarmentAsync(id, StoreId.Value, request);

        if (error is not null)
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: error);

        // Inlämningen finns inte, eller tillhör en annan butik
        if (garment is null)
            return NotFound();

        return Created($"/api/garments/{garment.Id}", garment);
    }
} 