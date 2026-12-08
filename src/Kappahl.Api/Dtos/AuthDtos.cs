using System.ComponentModel.DataAnnotations;

namespace Kappahl.Api.Dtos;

// Det som skickas in när man loggar in
public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

// Det som skickas tillbaka vid lyckad inloggning
public record LoginResponse(
    string Token,
    DateTime ExpiresAt,
    string Name,
    string Role,
    int? StoreId);

// Information om den som är inloggad just nu
public record MeResponse(
    int Id,
    string Name,
    string Email,
    string Role,
    int? StoreId);