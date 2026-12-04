// Program.cs: any kind of message, on any channel
string text = "Order 1042 has shipped and arrives on Friday";
var sms = new SmsChannel();

new Alert(sms).Send(text);
new Reminder(sms).Send(text);
new Reminder(new EmailChannel()).Send(text);
new Alert(new PushChannel()).Send(text);

