using System.Security.Claims;
using Kappahl.Api.Dtos;
using Kappahl.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kappahl.Api.Controllers;

// Bara admin får hantera konton (MB-5)
[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController(AdminService admin) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // Lista alla konton
    [HttpGet]
    public async Task<List<UserResponse>> GetAll() => await admin.GetUsersAsync();

    // US-4.1 Skapa användare
    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(CreateUserRequest request)
    {
        var (user, status, error) = await admin.CreateUserAsync(request);

        if (error is not null)
            return Problem(statusCode: status, title: error);

        return Created($"/api/users/{user!.Id}", user);
    }

    // US-4.2 Inaktivera konto
    [HttpPost("{id:int}/deactivate")]
    public async Task<ActionResult<UserResponse>> Deactivate(int id)
    {
        var (user, status, error) = await admin.DeactivateAsync(id, UserId);

        if (error is not null)
            return Problem(statusCode: status, title: error);

        return user!;
    }
} 