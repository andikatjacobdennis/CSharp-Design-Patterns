// Notifications.cs: one class for every kind of message and every channel
class AlertEmail
{
    public void Send(string text) => Console.WriteLine($"EMAIL  ALERT: {text}");
}

class AlertSms
{
    public void Send(string text) => Console.WriteLine($"SMS    {Shorten($"ALERT: {text}")}");

    private static string Shorten(string s) => s.Length <= 40 ? s : s[..37] + "...";
}

class ReminderEmail
{
    public void Send(string text) => Console.WriteLine($"EMAIL  Reminder: {text}");
}

class ReminderSms
{
    public void Send(string text) => Console.WriteLine($"SMS    Reminder: {text}");
}

