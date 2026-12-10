using Kappahl.Api.Data;
using Kappahl.Api.Dtos;
using Kappahl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Kappahl.Api.Services;

// Användare och butiker som admin hanterar (US-4.1, US-4.2 och US-4.3)
public class AdminService(AppDbContext db)
{
    // ---------- Användare ----------

    public async Task<List<UserResponse>> GetUsersAsync()
    {
        var users = await db.Set<User>()
            .Include(u => u.Store)
            .OrderBy(u => u.Name)
            .ToListAsync();

        return users.Select(ToResponse).ToList();
    }

    // US-4.1 Skapa användare.
    // Returnerar ett felmeddelande och en statuskod (400 eller 409) om något inte stämmer.
    public async Task<(UserResponse? User, int ErrorStatus, string? Error)> CreateUserAsync(CreateUserRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var role = request.Role!.Value;

        // Butikspersonal måste höra till en butik, samordnare och admin gör det inte
        if (role == Role.Butikspersonal && request.StoreId is null)
            return (null, 400, "Butikspersonal måste kopplas till en butik");

        if (role != Role.Butikspersonal && request.StoreId is not null)
            return (null, 400, "Bara butikspersonal kopplas till en butik");

        if (request.StoreId is int storeId && !await db.Set<Store>().AnyAsync(s => s.Id == storeId))
            return (null, 400, "Butiken finns inte");

        if (await db.Set<User>().AnyAsync(u => u.Email == email))
            return (null, 409, "Det finns redan ett konto med den e-postadressen");

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            // Lösenordet sparas aldrig i klartext, bara som en BCrypt-hash
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = role,
            StoreId = request.StoreId,
            IsActive = true
        };

        db.Set<User>().Add(user);
        await db.SaveChangesAsync();
        await db.Entry(user).Reference(u => u.Store).LoadAsync();

        return (ToResponse(user), 0, null);
    }

    // US-4.2 Inaktivera konto. Kontot tas inte bort, så historiken finns kvar.
    // Ett inaktiverat konto kan inte logga in.
    public async Task<(UserResponse? User, int ErrorStatus, string? Error)> DeactivateAsync(int id, int currentUserId)
    {
        if (id == currentUserId)
            return (null, 400, "Du kan inte inaktivera ditt eget konto");

        var user = await db.Set<User>()
            .Include(u => u.Store)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user is null)
            return (null, 404, "Användaren finns inte");

        user.IsActive = false;
        await db.SaveChangesAsync();

        return (ToResponse(user), 0, null);
    }

    // ---------- Butiker ----------

    public async Task<List<StoreResponse>> GetStoresAsync() =>
        await db.Set<Store>()
            .OrderBy(s => s.Name)
            .Select(s => new StoreResponse(s.Id, s.Name, s.City))
            .ToListAsync();

    // US-4.3 Skapa butik. Två butiker får inte ha samma namn.
    public async Task<(StoreResponse? Store, int ErrorStatus, string? Error)> CreateStoreAsync(CreateStoreRequest request)
    {
        var name = request.Name.Trim();

        if (await db.Set<Store>().AnyAsync(s => s.Name.ToLower() == name.ToLower()))
            return (null, 409, "Det finns redan en butik med det namnet");

        var store = new Store { Name = name, City = request.City.Trim() };
        db.Set<Store>().Add(store);
        await db.SaveChangesAsync();

        return (new StoreResponse(store.Id, store.Name, store.City), 0, null);
    }

    private static UserResponse ToResponse(User u) => new(
        u.Id, u.Name, u.Email, u.Role.ToString(), u.StoreId, u.Store?.Name, u.IsActive);
} 