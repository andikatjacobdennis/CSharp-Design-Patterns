// Program.cs: both apps ask the order desk
var desk = new OrderDesk(new Inventory(), new Payments(), new Shipping(), new Emails());

Console.WriteLine("Web shop orders PEN-2");
desk.PlaceOrder("PEN-2", 3.50m);

Console.WriteLine("Mobile app orders MUG-1");
desk.PlaceOrder("MUG-1", 8.00m);

