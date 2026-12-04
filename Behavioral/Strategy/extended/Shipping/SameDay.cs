// SameDay.cs: a new option, with its own price
class SameDay : IShippingOption
{
    public string Name => "same-day";
    public decimal Cost(decimal weightKg) => 12.00m + 2.00m * weightKg;
}

