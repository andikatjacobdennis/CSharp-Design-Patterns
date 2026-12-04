// Program.cs: checkout, with the real partner and with a fake
new Checkout(new PartnerPayAdapter(new PartnerPayClient())).PlaceOrder(49.99m);

Console.WriteLine();
new Checkout(new FakeGateway()).PlaceOrder(49.99m);

