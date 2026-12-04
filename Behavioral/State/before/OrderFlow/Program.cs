// Program.cs: pay, ship, then try to cancel
var order = new Order();

order.Pay();
order.Ship();
Console.WriteLine($"Status: {order.Status}");

order.Cancel();
Console.WriteLine($"Status: {order.Status}");

