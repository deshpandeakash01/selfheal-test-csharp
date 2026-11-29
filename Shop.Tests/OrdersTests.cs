using Shop;
using Xunit;

public class OrdersTests
{
    [Fact]
    public void LineTotal()
    {
        Assert.Equal(10400, Orders.LineTotal(2500, 4));
        Assert.Equal(0, Orders.LineTotal(1999, 0));
    }

    [Fact]
    public void OrderTotal() =>
        Assert.Equal(11682, Orders.OrderTotal(new[] { (2500, 4), (1000, 1) }, 10));

    [Fact]
    public void Shipping()
    {
        Assert.Equal(0, Orders.Shipping(50000));
        Assert.Equal(4900, Orders.Shipping(49999));
    }
}
