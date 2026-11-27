using Shop;
using Xunit;

public class PricingTests
{
    [Fact]
    public void AddTaxDefaultRate() => Assert.Equal(11800, Pricing.AddTax(10000));

    [Fact]
    public void AddTaxGivenRate() => Assert.Equal(10500, Pricing.AddTax(10000, 5));

    [Fact]
    public void ApplyDiscount()
    {
        Assert.Equal(9000, Pricing.ApplyDiscount(10000, 10));
        Assert.Equal(10000, Pricing.ApplyDiscount(10000, 0));
    }
}
