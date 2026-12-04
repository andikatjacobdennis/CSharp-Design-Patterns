// FraudCheck.cs: a new service the business added
class FraudCheck
{
    public bool Approve(decimal amount)
    {
        if (amount > 1_000m)
        {
            Console.WriteLine($"  Fraud check: {amount:0.00} held for review");
            return false;
        }
        return true;
    }
}

