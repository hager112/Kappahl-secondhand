using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Kappahl.Tests;

public class AdminTests(TestFactory factory) : IClassFixture<TestFactory>
{
    // Roller skickas som siffror: Butikspersonal = 0, Samordnare = 1, Admin = 2
    private const int Butikspersonal = 0;
    private const int Samordnare = 1;

    // Nordstan har butiks-id 1 i testdatan
    private const int Nordstan = 1;

    private async Task<HttpClient> LoginAs(string email, string password = "Test123!")
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = json.GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    // Unik e-post för varje test, så att testerna inte krockar med varandra
    private static string NewEmail() => $"ny{Guid.NewGuid():N}@test.se";

    private static object NewUser(string email, int role = Butikspersonal, int? storeId = Nordstan, string password = "Hemligt123") => new
    {
        name = "Ny Personal",
        email,
        password,
        role,
        storeId
    };

    private static async Task<List<JsonElement>> ReadList(HttpResponseMessage response)
    {
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.EnumerateArray().ToList();
    }

    // ---------- US-4.1 Skapa användare ----------

    [Fact]
    public async Task Admin_ser_alla_anvandare()
    {
        var ahmed = await LoginAs("ahmed@test.se");

        var response = await ahmed.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var users = await ReadList(response);
        Assert.True(users.Count >= 5);
    }

    [Fact]
    public async Task Admin_skapar_butikspersonal_som_kan_logga_in()
    {
        var ahmed = await LoginAs("ahmed@test.se");
        var email = NewEmail();

        var response = await ahmed.PostAsJsonAsync("/api/users", NewUser(email));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var login = await factory.CreateClient().PostAsJsonAsync("/api/auth/login",
            new { email, password = "Hemligt123" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Fact]
    public async Task Butikspersonal_utan_butik_ger_400()
    {
        var ahmed = await LoginAs("ahmed@test.se");

        var response = await ahmed.PostAsJsonAsync("/api/users", NewUser(NewEmail(), storeId: null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Samordnare_med_butik_ger_400()
    {
        var ahmed = await LoginAs("ahmed@test.se");

        var response = await ahmed.PostAsJsonAsync("/api/users", NewUser(NewEmail(), role: Samordnare));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Upptagen_epost_ger_409()
    {
        var ahmed = await LoginAs("ahmed@test.se");

        var response = await ahmed.PostAsJsonAsync("/api/users", NewUser("amira@test.se"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task For_kort_losenord_ger_400()
    {
        var ahmed = await LoginAs("ahmed@test.se");

        var response = await ahmed.PostAsJsonAsync("/api/users", NewUser(NewEmail(), password: "kort"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ---------- US-4.2 Inaktivera konto ----------

    [Fact]
    public async Task Inaktiverat_konto_kan_inte_logga_in()
    {
        var ahmed = await LoginAs("ahmed@test.se");
        var email = NewEmail();
        var created = await ahmed.PostAsJsonAsync("/api/users", NewUser(email));
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

        var response = await ahmed.PostAsync($"/api/users/{id}/deactivate", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var login = await factory.CreateClient().PostAsJsonAsync("/api/auth/login",
            new { email, password = "Hemligt123" });
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task Admin_kan_inte_inaktivera_sig_sjalv()
    {
        var ahmed = await LoginAs("ahmed@test.se");
        var users = await ReadList(await ahmed.GetAsync("/api/users"));
        var ahmedId = users.First(u => u.GetProperty("email").GetString() == "ahmed@test.se")
            .GetProperty("id").GetInt32();

        var response = await ahmed.PostAsync($"/api/users/{ahmedId}/deactivate", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ---------- MB-5 Bara admin hanterar konton ----------

    [Fact]
    public async Task Samordnare_kan_inte_se_anvandare()
    {
        var kim = await LoginAs("kim@test.se");

        var response = await kim.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Butikspersonal_kan_inte_skapa_konton()
    {
        var amira = await LoginAs("amira@test.se");

        var response = await amira.PostAsJsonAsync("/api/users", NewUser(NewEmail()));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // ---------- US-4.3 Skapa butik ----------

    [Fact]
    public async Task Admin_skapar_butik_men_inte_tva_med_samma_namn()
    {
        var ahmed = await LoginAs("ahmed@test.se");
        var name = $"Testbutik {Guid.NewGuid():N}";

        var first = await ahmed.PostAsJsonAsync("/api/stores", new { name, city = "Borås" });
        var second = await ahmed.PostAsJsonAsync("/api/stores", new { name, city = "Borås" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Butikspersonal_kan_inte_skapa_butik()
    {
        var amira = await LoginAs("amira@test.se");

        var response = await amira.PostAsJsonAsync("/api/stores", new { name = "Ny butik", city = "Borås" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
} 