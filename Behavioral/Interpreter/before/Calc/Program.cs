// Program.cs: two sums
foreach (string sum in new[] { "2 + 3 * 4", "2 * 3 + 4" })
    Console.WriteLine($"{sum} = {Calculator.Evaluate(sum)}");

