using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Kappahl.Tests;

public class CoordinatorTests(TestFactory factory) : IClassFixture<TestFactory>
{
    // Body har kategori-id 6 och grundpris 30 kr i testdatan.
    // Den används bara här, så att ändrade grundpriser inte påverkar andra tester.
    private const int Body = 6;

    private async Task<HttpClient> LoginAs(string email)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email, password = "Test123!" });
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = json.GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    private static async Task<List<JsonElement>> ReadList(HttpResponseMessage response)
    {
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.EnumerateArray().ToList();
    }

    // ---------- Kategorier ----------

    [Fact]
    public async Task Butikspersonal_ser_kategorier_med_grundpris()
    {
        var amira = await LoginAs("amira@test.se");

        var response = await amira.GetAsync("/api/categories");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var categories = await ReadList(response);
        Assert.Equal(6, categories.Count);
    }

    // ---------- US-3.1 Sätta grundpris och US-3.3 Senast ändrat av ----------

    [Fact]
    public async Task Samordnare_andrar_grundpris_och_nya_prisforslag_anvander_det()
    {
        var kim = await LoginAs("kim@test.se");

        var response = await kim.PutAsJsonAsync($"/api/categories/{Body}", new { basePrice = 40 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(40m, json.GetProperty("basePrice").GetDecimal());
        Assert.NotEqual(JsonValueKind.Null, json.GetProperty("updatedBy").ValueKind);

        // Nytt prisförslag för Body i skick A ska nu bli 40 kr
        var amira = await LoginAs("amira@test.se");
        var suggestion = await amira.GetAsync($"/api/price-suggestion?categoryId={Body}&condition=A");
        var suggestionJson = await suggestion.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(40m, suggestionJson.GetProperty("suggestedPrice").GetDecimal());
    }

    [Fact]
    public async Task Butikspersonal_kan_inte_andra_grundpris()
    {
        var amira = await LoginAs("amira@test.se");

        var response = await amira.PutAsJsonAsync($"/api/categories/{Body}", new { basePrice = 1 });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Grundpris_noll_ger_400()
    {
        var kim = await LoginAs("kim@test.se");

        var response = await kim.PutAsJsonAsync($"/api/categories/{Body}", new { basePrice = 0 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Okand_kategori_ger_404()
    {
        var kim = await LoginAs("kim@test.se");

        var response = await kim.PutAsJsonAsync("/api/categories/999", new { basePrice = 50 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---------- US-3.2 Översikt per butik ----------

    [Fact]
    public async Task Samordnare_ser_sammanstallda_siffror_for_alla_butiker()
    {
        var kim = await LoginAs("kim@test.se");

        var response = await kim.GetAsync("/api/stats/stores");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stores = await ReadList(response);

        // Minst de tre butikerna i testdatan. Admin kan ha skapat fler.
        Assert.True(stores.Count >= 3);

        // Mölndal har inga plagg, så den ska visa 0 utan att något går sönder
        Assert.Contains(stores, s => s.GetProperty("registered").GetInt32() == 0);
    }

    [Fact]
    public async Task Butikspersonal_kan_inte_se_oversikten()
    {
        var amira = await LoginAs("amira@test.se");

        var response = await amira.GetAsync("/api/stats/stores");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Utan_token_ger_401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/stats/stores");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
} 