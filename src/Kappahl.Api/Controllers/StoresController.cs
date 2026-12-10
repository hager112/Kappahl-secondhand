using Kappahl.Api.Dtos;
using Kappahl.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kappahl.Api.Controllers;

// Bara admin får hantera butiker (MB-5)
[ApiController]
[Route("api/stores")]
[Authorize(Roles = "Admin")]
public class StoresController(AdminService admin) : ControllerBase
{
    // Lista alla butiker, används också när admin skapar butikspersonal
    [HttpGet]
    public async Task<List<StoreResponse>> GetAll() => await admin.GetStoresAsync();

    // US-4.3 Skapa butik
    [HttpPost]
    public async Task<ActionResult<StoreResponse>> Create(CreateStoreRequest request)
    {
        var (store, status, error) = await admin.CreateStoreAsync(request);

        if (error is not null)
            return Problem(statusCode: status, title: error);

        return Created($"/api/stores/{store!.Id}", store);
    }
} 