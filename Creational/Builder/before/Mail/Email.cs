// Email.cs: an email with many optional parts
class Email(string to, string subject, string body, string? cc, bool isHtml, bool isUrgent, bool trackOpens)
{
    public void Send()
    {
        Console.WriteLine($"To: {to}{(cc is null ? "" : $" (cc {cc})")}");
        Console.WriteLine($"Subject: {subject}");
        Console.WriteLine($"Format: {(isHtml ? "HTML" : "plain text")}");
        Console.WriteLine($"Urgent: {(isUrgent ? "yes" : "no")}");
        Console.WriteLine($"Track opens: {(trackOpens ? "yes" : "no")}");
        Console.WriteLine($"Body: {body}");
    }
}

