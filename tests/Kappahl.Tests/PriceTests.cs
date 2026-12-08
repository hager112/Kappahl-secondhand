using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Kappahl.Api.Controllers;
using Kappahl.Api.Dtos;

namespace Kappahl.Tests;

// Integrationstester för US-2.2 Få prisförslag
public class PriceTests(TestFactory factory) : IClassFixture<TestFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task LoginAs(string email)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Test123!"));
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
    }

    [Fact]
    public async Task Ytterplagg_skick_B_ger_prisforslag_70()
    {
        // Ytterplagg har grundpris 100 kr i testdatan (kategori 1)
        await LoginAs("amira@test.se");

        var response = await _client.GetAsync("/api/price-suggestion?categoryId=1&condition=B");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PriceSuggestionResponse>();
        Assert.Equal(70m, body!.SuggestedPrice);
    }

    [Fact]
    public async Task Okand_kategori_ger_404()
    {
        await LoginAs("amira@test.se");

        var response = await _client.GetAsync("/api/price-suggestion?categoryId=999&condition=A");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Samordnare_far_inte_hamta_prisforslag_403()
    {
        await LoginAs("kim@test.se"); 

        var response = await _client.GetAsync("/api/price-suggestion?categoryId=1&condition=A");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}