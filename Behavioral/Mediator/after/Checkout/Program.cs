// Program.cs: the customer picks delivery, changes to pickup, then adds gift wrap
var form = new CheckoutForm();
var delivery = new DeliveryOption(form);
var pickup = new PickupOption(form);
var giftWrap = new GiftWrapBox(form);

delivery.Choose();
pickup.Choose();
giftWrap.Tick();
Console.WriteLine($"Charged at checkout: {form.Price.Total:0.00}");

