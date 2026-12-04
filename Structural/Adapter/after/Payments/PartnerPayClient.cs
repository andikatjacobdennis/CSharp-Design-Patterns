// PartnerPayClient.cs: from the partner's package; we can't edit this class
class PartnerPayClient
{
    public void SendPayment(int amountInPence, string currency) =>
        Console.WriteLine($"Partner charged {amountInPence} pence ({currency})");
}

