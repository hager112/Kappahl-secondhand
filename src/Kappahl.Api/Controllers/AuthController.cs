using System.Security.Claims;
using Kappahl.Api.Data;
using Kappahl.Api.Dtos;
using Kappahl.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 

namespace Kappahl.Api.Controllers; 

[ApiController]
[Route("api/auth")]
public class AuthController(AppDbContext db, TokenService tokens, LoginAttemptService attempts) : ControllerBase
{
    // US-1.1 Logga in
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        // Tak för inloggningsförsök
        if (attempts.IsLocked(request.Email))
            return Problem(statusCode: StatusCodes.Status429TooManyRequests,
                title: "För många misslyckade inloggningsförsök. Försök igen om 15 minuter.");

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        // Samma svar för fel e-post, fel lösenord och inaktiverat konto,
        // så att ingen kan ta reda på vilka konton som finns
        if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            attempts.RegisterFailure(request.Email);
            return Problem(statusCode: StatusCodes.Status401Unauthorized,
                title: "Fel e-post eller lösenord");
        }

        attempts.Reset(request.Email);
        var (token, expiresAt) = tokens.CreateToken(user);
        return new LoginResponse(token, expiresAt, user.Name, user.Role.ToString(), user.StoreId);
    }

    // Vem är inloggad? Används av frontend efter inloggning.
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<MeResponse>> Me()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await db.Users.FindAsync(id);
        if (user is null || !user.IsActive) return Unauthorized();
        return new MeResponse(user.Id, user.Name, user.Email, user.Role.ToString(), user.StoreId);
    }
}