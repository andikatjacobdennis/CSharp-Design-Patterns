// Program.cs: checkout, plugged into the partner through the adapter
new Checkout(new PartnerPayAdapter(new PartnerPayClient())).PlaceOrder(49.99m);

