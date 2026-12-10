using Kappahl.Api.Dtos;
using Kappahl.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kappahl.Api.Controllers;

[ApiController]
[Route("api/stats")]
[Authorize(Roles = "Samordnare")]
public class StatsController(StatsService stats) : ControllerBase
{
    // US-3.2 Översikt per butik: antal, andel sålda inom 30 dagar, snittid och mål
    [HttpGet("stores")]
    public async Task<List<StoreStatsResponse>> Stores() => await stats.GetStoreStatsAsync();
} 