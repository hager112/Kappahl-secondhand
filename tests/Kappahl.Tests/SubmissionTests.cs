using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Kappahl.Tests;

public class SubmissionTests(TestFactory factory) : IClassFixture<TestFactory>
{
    // Ytterplagg har kategori-id 1 och grundpris 100 kr i testdatan.
    // Skick B ger faktor 0,7, alltså prisförslaget 70 kr. 20 % ger spannet 56–84 kr.
    private const int Ytterplagg = 1;

    // Enum-värden skickas som siffror: Brand Kappahl = 0, Condition B = 1.
    private const int Kappahl = 0;
    private const int SkickB = 1;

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

    private static async Task<int> CreateSubmission(HttpClient client)
    {
        var response = await client.PostAsync("/api/submissions", null);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("id").GetInt32();
    }

    private static object Garment(
        int categoryId = Ytterplagg, string size = "M", decimal? price = null, string? priceComment = null) => new
    {
        brand = Kappahl,
        categoryId,
        size,
        condition = SkickB,
        price,
        priceComment
    };

    // ---------- US-2.1 Registrera plagg ----------

    [Fact]
    public async Task Butikspersonal_registrerar_plagg_och_far_prisforslag_och_nummer()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);

        var response = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments", Garment());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(70m, json.GetProperty("suggestedPrice").GetDecimal());
        Assert.Equal(70m, json.GetProperty("price").GetDecimal());
        Assert.StartsWith("P", json.GetProperty("number").GetString());
    }

    [Fact]
    public async Task Tva_plagg_pa_samma_inlamning_far_olika_nummer()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);

        var first = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments", Garment());
        var second = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments", Garment());

        var firstNumber = (await first.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("number").GetString();
        var secondNumber = (await second.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("number").GetString();
        Assert.NotEqual(firstNumber, secondNumber);
    }

    [Fact]
    public async Task Okand_kategori_ger_400()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);

        var response = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments", Garment(categoryId: 999));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Tom_storlek_ger_400()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);

        var response = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments", Garment(size: ""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Personal_i_annan_butik_kan_inte_lagga_plagg_i_inlamningen()
    {
        var amira = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(amira);

        var lina = await LoginAs("lina@test.se");
        var response = await lina.PostAsJsonAsync($"/api/submissions/{submissionId}/garments", Garment());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Samordnare_kan_inte_skapa_inlamning()
    {
        var client = await LoginAs("kim@test.se");

        var response = await client.PostAsync("/api/submissions", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Utan_token_ger_401()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsync("/api/submissions", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- US-2.7 Flera plagg på samma inlämning ----------

    [Fact]
    public async Task Inlamningen_visar_alla_registrerade_plagg()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);
        await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments", Garment());
        await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments", Garment(size: "L"));

        var response = await client.GetAsync($"/api/submissions/{submissionId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(2, json.GetProperty("garments").GetArrayLength());
    }

    [Fact]
    public async Task Personal_i_annan_butik_kan_inte_se_inlamningen()
    {
        var amira = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(amira);

        var lina = await LoginAs("lina@test.se");
        var response = await lina.GetAsync($"/api/submissions/{submissionId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---------- US-2.6 Justera pris med motivering ----------

    [Fact]
    public async Task Justerat_pris_inom_20_procent_med_motivering_sparas()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);

        var response = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments",
            Garment(price: 80, priceComment: "Nästan oanvänd"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(70m, json.GetProperty("suggestedPrice").GetDecimal());
        Assert.Equal(80m, json.GetProperty("price").GetDecimal());
        Assert.Equal("Nästan oanvänd", json.GetProperty("priceComment").GetString());
    }

    [Fact]
    public async Task Justerat_pris_utan_motivering_ger_400()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);

        var response = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments",
            Garment(price: 80));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Pris_mer_an_20_procent_over_forslaget_ger_400()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);

        var response = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments",
            Garment(price: 85, priceComment: "Märkesplagg"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Pris_mer_an_20_procent_under_forslaget_ger_400()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);

        var response = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments",
            Garment(price: 50, priceComment: "Liten fläck"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Samma_pris_som_forslaget_kraver_ingen_motivering()
    {
        var client = await LoginAs("amira@test.se");
        var submissionId = await CreateSubmission(client);

        var response = await client.PostAsJsonAsync($"/api/submissions/{submissionId}/garments",
            Garment(price: 70));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
} 