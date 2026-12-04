// Program.cs: the web shop and the mobile app each place an order
var inventory = new Inventory();
var payments = new Payments();
var shipping = new Shipping();
var emails = new Emails();

Console.WriteLine("Web shop orders PEN-2");
if (inventory.Reserve("PEN-2"))
{
    payments.Charge(3.50m);
    shipping.Book("PEN-2");
    emails.Confirm("PEN-2");
}

Console.WriteLine("Mobile app orders MUG-1");
payments.Charge(8.00m);
if (inventory.Reserve("MUG-1"))
{
    shipping.Book("MUG-1");
    emails.Confirm("MUG-1");
}

