// InvoiceService.cs: a new subscriber; Order doesn't change
class InvoiceService
{
    public void OnShipped(object? sender, OrderShippedEventArgs e) =>
        Console.WriteLine($"  Invoices: invoice raised for order {e.OrderId}");
}

