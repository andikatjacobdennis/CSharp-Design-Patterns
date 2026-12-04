// Program.cs: subscribe, ship, unsubscribe
var email = new EmailService();
var analytics = new AnalyticsService();
var loyalty = new LoyaltyService();
var invoices = new InvoiceService();

var order = new Order(1042);
order.Shipped += email.OnShipped;
order.Shipped += analytics.OnShipped;
order.Shipped += loyalty.OnShipped;
order.Shipped += invoices.OnShipped;
order.Ship();

Console.WriteLine();
var second = new Order(1043);
second.Shipped += email.OnShipped;
second.Shipped += analytics.OnShipped;
second.Shipped += invoices.OnShipped;
second.Shipped -= analytics.OnShipped;
second.Ship();

