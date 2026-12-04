// Program.cs: pay, ship, try to cancel, then deliver
var order = new Order();

order.Pay();
order.Ship();
Console.WriteLine($"Status: {order.Status}");

order.Cancel();
Console.WriteLine($"Status: {order.Status}");

order.Deliver();
Console.WriteLine($"Status: {order.Status}");

