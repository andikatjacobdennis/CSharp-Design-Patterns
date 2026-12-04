// ShippingCalculator.cs: one method for every shipping option
class ShippingCalculator
{
    public decimal Cost(string option, decimal weightKg) => option switch
    {
        "standard" => 3.00m + 0.50m * weightKg,
        "express" => 8.00m + 1.00m * weightKg,
        _ => 0m, // pickup is free
    };
}

