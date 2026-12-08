using Kappahl.Api.Models;
using Kappahl.Api.Services; 

namespace Kappahl.Tests;

// Enhetstester för US-2.2 Få prisförslag (kundsvar 5)
public class PriceServiceTests
{
    [Theory]
    [InlineData(Condition.A, 1.0)]
    [InlineData(Condition.B, 0.7)]
    [InlineData(Condition.C, 0.4)]
    public void Factor_ger_ratt_faktor_for_varje_skick(Condition condition, double expected)
    {
        Assert.Equal((decimal)expected, PriceService.Factor(condition));
    }

    [Theory]
    [InlineData(100, Condition.A, 100)]
    [InlineData(100, Condition.B, 70)]
    [InlineData(100, Condition.C, 40)]
    public void Suggest_grundpris_100_ger_ratt_pris_per_skick(decimal basePrice, Condition condition, decimal expected)
    {
        Assert.Equal(expected, PriceService.Suggest(basePrice, condition));
    }

    [Fact]
    public void Suggest_avrundar_till_hela_kronor()
    {
        // 75 × 0,7 = 52,5 avrundas till 53
        Assert.Equal(53m, PriceService.Suggest(75m, Condition.B));
    }

    [Fact]
    public void Suggest_med_negativt_grundpris_nekas()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PriceService.Suggest(-10m, Condition.A));
    }
}