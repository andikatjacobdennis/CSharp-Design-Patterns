// Program.cs: checkout calls the partner directly
var partner = new PartnerPayClient();
decimal total = 49.99m;

Console.WriteLine($"Order total: {total:0.00}");
partner.SendPayment((int)total, "GBP");

