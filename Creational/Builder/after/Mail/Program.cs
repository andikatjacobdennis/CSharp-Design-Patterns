// Program.cs: emails, built step by step
Email newsletter = new Email.Builder()
    .To("team@example.com")
    .Subject("March news")
    .HtmlBody("<h1>Hello!</h1>")
    .Build();
newsletter.Send();

Console.WriteLine();
Email reminder = new Email.Builder()
    .To("ops@example.com")
    .Cc("lead@example.com")
    .Subject("Server patch tonight")
    .TextBody("Please log off by 10 pm.")
    .Urgent()
    .TrackOpens()
    .Build();
reminder.Send();

Console.WriteLine();
try
{
    _ = new Email.Builder().Subject("No one to send to").Build();
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Not sent: {e.Message}");
}

