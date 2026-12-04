// Options.cs: one class for each shipping option
class Standard : IShippingOption
{
    public string Name => "standard";
    public decimal Cost(decimal weightKg) => 3.00m + 0.50m * weightKg;
}

class Express : IShippingOption
{
    public string Name => "express";
    public decimal Cost(decimal weightKg) => 8.00m + 1.00m * weightKg;
}

class Pickup : IShippingOption
{
    public string Name => "pickup";
    public decimal Cost(decimal weightKg) => 0m;
}

class Overnight : IShippingOption
{
    public string Name => "overnight";
    public decimal Cost(decimal weightKg) => 15.00m + 1.50m * weightKg;
}

