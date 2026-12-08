using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Kappahl.Api.Dtos;

namespace Kappahl.Tests;

// Integrationstester för US-1.1 Logga in och MB-3
public class AuthTests(TestFactory factory) : IClassFixture<TestFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private Task<HttpResponseMessage> Login(string email, string password) =>
        _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));

    [Fact]
    public async Task Login_med_ratt_uppgifter_ger_200_och_token()
    {
        var response = await Login("amira@test.se", "Test123!");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.False(string.IsNullOrEmpty(body!.Token));
        Assert.Equal("Butikspersonal", body.Role);
    }

    [Fact]
    public async Task Login_med_fel_losenord_ger_401()
    {
        var response = await Login("kim@test.se", "FelLosenord!");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_med_inaktiverat_konto_ger_401()
    {
        // Elin är inaktiverad i testdatan
        var response = await Login("elin@test.se", "Test123!");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task MB3_anrop_utan_token_ger_401()
    {
        var response = await _client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_med_token_visar_ratt_anvandare()
    {
        var login = await (await Login("ahmed@test.se", "Test123!")).Content.ReadFromJsonAsync<LoginResponse>();
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var me = await response.Content.ReadFromJsonAsync<MeResponse>();
        Assert.Equal("Admin", me!.Role);
    }

    [Fact]
    public async Task Fem_misslyckade_forsok_sparrar_inloggning_med_429()
    {
        for (var i = 0; i < 5; i++)
            await Login("okand@test.se", "Fel!"); 

        var response = await Login("okand@test.se", "Fel!");

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }
}