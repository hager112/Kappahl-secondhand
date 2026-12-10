using System.ComponentModel.DataAnnotations;
using Kappahl.Api.Models;

namespace Kappahl.Api.Dtos;

// En användare som admin ser den. Lösenordet lämnas aldrig ut.
public record UserResponse(
    int Id,
    string Name,
    string Email,
    string Role,
    int? StoreId,
    string? Store,
    bool IsActive);

// Nytt konto som admin skapar (US-4.1)
public record CreateUserRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required, EmailAddress, StringLength(200)] string Email,
    [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Lösenordet måste vara minst 8 tecken")] string Password,
    [Required] Role? Role,
    int? StoreId);

// En butik (US-4.3)
public record StoreResponse(
    int Id,
    string Name,
    string City);

// Ny butik som admin skapar (US-4.3)
public record CreateStoreRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required, StringLength(100, MinimumLength = 2)] string City); 