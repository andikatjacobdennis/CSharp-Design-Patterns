// Program.cs: the customer picks delivery, then changes to pickup
var address = new AddressBox();
var price = new PriceLabel();
var delivery = new DeliveryOption(address, price);
var pickup = new PickupOption(address);

delivery.Choose();
pickup.Choose();
Console.WriteLine($"Charged at checkout: {price.Total:0.00}");

