// OrderDesk.cs: the facade; the one place that knows the steps and their order
class OrderDesk(Inventory inventory, Payments payments, Shipping shipping, Emails emails)
{
    public bool PlaceOrder(string sku, decimal amount)
    {
        if (!inventory.Reserve(sku))
            return false;

        payments.Charge(amount);
        shipping.Book(sku);
        emails.Confirm(sku);
        return true;
    }
}

