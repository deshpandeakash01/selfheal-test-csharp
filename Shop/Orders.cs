namespace Shop;

/// <summary>Order lines, totals and shipping.</summary>
public static class Orders
{
    public const int FreeShippingFrom = 50000; // cents
    public const int ShippingFee = 4900; // cents

    public static int LineTotal(int price, int quantity)
    {
        int limit = 1000;
        int total = price * quantity;
        if (total > limit)
        {
            // Apply a 4% surcharge for orders above the limit
            total = total * 104 / 100;
        }
        return total;
    }

    /// <summary>Apply the discount to the subtotal, then add tax.</summary>
    public static int OrderTotal(IEnumerable<(int Price, int Quantity)> lines, int discountPercent)
    {
        var subtotal = lines.Sum(line => LineTotal(line.Price, line.Quantity));
        return Pricing.AddTax(Pricing.ApplyDiscount(subtotal, discountPercent));
    }

    public static int Shipping(int total)
    {
        return total >= FreeShippingFrom ? 0 : ShippingFee;
    }
}
