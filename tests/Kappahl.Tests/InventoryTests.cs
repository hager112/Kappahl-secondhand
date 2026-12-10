using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Kappahl.Tests;

public class InventoryTests(TestFactory factory) : IClassFixture<TestFactory>
{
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

    // Registrerar ett nytt plagg (Ytterplagg, skick B) och returnerar id och plaggnummer
    private static async Task<(int Id, string Number)> RegisterGarment(HttpClient client)
    {
        var submission = await client.PostAsync("/api/submissions", null);
        var submissionId = (await submission.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

        var response = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments",
            new { brand = 0, categoryId = 1, size = "M", condition = 1 });
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return (json.GetProperty("id").GetInt32(), json.GetProperty("number").GetString()!);
    }

    private static async Task<List<JsonElement>> ReadList(HttpResponseMessage response)
    {
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.EnumerateArray().ToList();
    }

    // ---------- US-2.3 Se min butiks plagg och US-2.8 Sök ----------

    [Fact]
    public async Task Sok_pa_plaggnummer_hittar_plagget()
    {
        var amira = await LoginAs("amira@test.se");
        var (_, number) = await RegisterGarment(amira);

        var response = await amira.GetAsync($"/api/garments?search={number}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var garments = await ReadList(response);
        Assert.Contains(garments, g => g.GetProperty("number").GetString() == number);
    }

    [Fact]
    public async Task Butikspersonal_ser_inte_annan_butiks_plagg()
    {
        var lina = await LoginAs("lina@test.se");
        var (_, number) = await RegisterGarment(lina);

        var amira = await LoginAs("amira@test.se");
        var response = await amira.GetAsync($"/api/garments?search={number}");

        var garments = await ReadList(response);
        Assert.DoesNotContain(garments, g => g.GetProperty("number").GetString() == number);
    }

    [Fact]
    public async Task Samordnare_far_inte_se_enskilda_plagg()
    {
        var kim = await LoginAs("kim@test.se");

        var response = await kim.GetAsync("/api/garments");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Okand_status_ger_400()
    {
        var amira = await LoginAs("amira@test.se");

        var response = await amira.GetAsync("/api/garments?status=Borttagen");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ---------- US-2.9 Plagg äldre än 60 dagar ----------

    [Fact]
    public async Task Osalt_plagg_aldre_an_60_dagar_visas_som_till_atervinning()
    {
        var amira = await LoginAs("amira@test.se");

        var response = await amira.GetAsync("/api/garments?status=TillAtervinning");

        var garments = await ReadList(response);
        Assert.NotEmpty(garments);
        Assert.All(garments, g => Assert.Equal("TillAtervinning", g.GetProperty("status").GetString()));
    }

    // ---------- US-2.4 Markera plagg som sålt ----------

    [Fact]
    public async Task Butikspersonal_markerar_plagg_som_salt()
    {
        var amira = await LoginAs("amira@test.se");
        var (id, _) = await RegisterGarment(amira);

        var response = await amira.PostAsync($"/api/garments/{id}/sold", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Salt", json.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, json.GetProperty("soldAt").ValueKind);
    }

    [Fact]
    public async Task Samma_plagg_kan_inte_saljas_tva_ganger()
    {
        var amira = await LoginAs("amira@test.se");
        var (id, _) = await RegisterGarment(amira);
        await amira.PostAsync($"/api/garments/{id}/sold", null);

        var response = await amira.PostAsync($"/api/garments/{id}/sold", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Personal_i_annan_butik_kan_inte_markera_plagg_som_salt()
    {
        var amira = await LoginAs("amira@test.se");
        var (id, _) = await RegisterGarment(amira);

        var lina = await LoginAs("lina@test.se");
        var response = await lina.PostAsync($"/api/garments/{id}/sold", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---------- US-2.10 Ändringshistorik ----------

    [Fact]
    public async Task Historiken_visar_vem_som_salde_plagget()
    {
        var amira = await LoginAs("amira@test.se");
        var (id, _) = await RegisterGarment(amira);
        await amira.PostAsync($"/api/garments/{id}/sold", null);

        var response = await amira.GetAsync($"/api/garments/{id}/history");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var history = await ReadList(response);
        var entry = Assert.Single(history);
        Assert.Equal("Status", entry.GetProperty("field").GetString());
        Assert.Equal("Salt", entry.GetProperty("newValue").GetString());
    }
} 