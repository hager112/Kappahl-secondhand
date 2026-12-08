using Microsoft.AspNetCore.Mvc.Testing;

// Kör testerna i tur och ordning, så att de inte delar databas samtidigt
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Kappahl.Tests;

// Startar hela API:t i minnet med en egen testdatabas och en testnyckel
public class TestFactory : WebApplicationFactory<Program>
{
    public TestFactory() 
    {
        var dbFile = Path.Combine(Path.GetTempPath(), $"kappahl-test-{Guid.NewGuid()}.db");
        Environment.SetEnvironmentVariable("ConnectionStrings__Default", $"Data Source={dbFile}");
        Environment.SetEnvironmentVariable("Jwt__Key", "test-nyckel-endast-for-tester-minst-32-tecken");
    }
}