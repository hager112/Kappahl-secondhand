using Kappahl.Api.Models;

namespace Kappahl.Api.Services;

// Prisregler enligt kundens svar (kundsvar 5):
// Prisförslag = grundpris för kategorin × faktor för skicket.
public static class PriceService
{
    public static decimal Factor(Condition condition) => condition switch
    {
        Condition.A => 1.0m,   // som nytt
        Condition.B => 0.7m,   // lite använt
        Condition.C => 0.4m,   // synligt använt
        _ => throw new ArgumentOutOfRangeException(nameof(condition))
    };

    // Avrundas till hela kronor
    public static decimal Suggest(decimal basePrice, Condition condition)
    {
        if (basePrice < 0)
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Grundpriset kan inte vara negativt.");

        return Math.Round(basePrice * Factor(condition), 0, MidpointRounding.AwayFromZero);
    }
}