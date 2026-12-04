// Program.cs: show every option on the checkout page
string[] options = ["standard", "express", "pickup", "overnight"];
var calculator = new ShippingCalculator();

foreach (string option in options)
    Console.WriteLine($"{option,-10} {calculator.Cost(option, 2m),6:0.00}");

