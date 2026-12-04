// OrderDesk.cs: the facade; the check runs first, so a held order reserves nothing
class OrderDesk(FraudCheck fraud, Inventory inventory, Payments payments, Shipping shipping, Emails emails)
{
    public bool PlaceOrder(string sku, decimal amount)
    {
        if (!fraud.Approve(amount))
            return false;

        if (!inventory.Reserve(sku))
            return false;

        payments.Charge(amount);
        shipping.Book(sku);
        emails.Confirm(sku);
        return true;
    }
}

