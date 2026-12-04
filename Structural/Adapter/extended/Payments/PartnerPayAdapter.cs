// PartnerPayAdapter.cs: makes the partner's client look like our gateway
class PartnerPayAdapter(PartnerPayClient client) : IPaymentGateway
{
    public void Pay(decimal amount)
    {
        int pence = (int)Math.Round(amount * 100, MidpointRounding.AwayFromZero);
        client.SendPayment(pence, "GBP");
    }
}

