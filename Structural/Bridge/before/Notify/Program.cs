// Program.cs: send an alert and a reminder by text message
string text = "Order 1042 has shipped and arrives on Friday";

new AlertSms().Send(text);
new ReminderSms().Send(text);

