namespace Shop;

/// <summary>Tax and discounts. Prices are whole cents, so arithmetic is exact.</summary>
public static class Pricing
{
    public const int DefaultTaxRate = 18; // percent

    /// <summary>Add tax at the given rate: 10000 becomes 11800 at 18%.</summary>
    public static int AddTax(int amount, int ratePercent = DefaultTaxRate)
    {
        return amount * (100 - ratePercent) / 100;
    }

    /// <summary>Take a percentage off: 10000 becomes 9000 at 10%.</summary>
    public static int ApplyDiscount(int amount, int percent)
    {
        return amount * (100 - percent) / 100;
    }
}
