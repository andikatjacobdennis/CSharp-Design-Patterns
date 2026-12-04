// FakeGateway.cs: for tests, no real money moves
class FakeGateway : IPaymentGateway
{
    public void Pay(decimal amount) => Console.WriteLine($"(test) would charge {amount:0.00}");
}

