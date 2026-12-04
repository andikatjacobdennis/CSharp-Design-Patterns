// Email.cs: an email that can only be made by its builder
sealed class Email
{
    public string To { get; private init; } = "";
    public string Subject { get; private init; } = "";
    public string Body { get; private init; } = "";
    public string? Cc { get; private init; }
    public bool IsHtml { get; private init; }
    public bool IsUrgent { get; private init; }
    public bool TrackOpens { get; private init; }

    private Email() { }

    public void Send()
    {
        Console.WriteLine($"To: {To}{(Cc is null ? "" : $" (cc {Cc})")}");
        Console.WriteLine($"Subject: {Subject}");
        Console.WriteLine($"Format: {(IsHtml ? "HTML" : "plain text")}");
        Console.WriteLine($"Urgent: {(IsUrgent ? "yes" : "no")}");
        Console.WriteLine($"Track opens: {(TrackOpens ? "yes" : "no")}");
        Console.WriteLine($"Body: {Body}");
    }

    public sealed class Builder
    {
        private string? _to, _subject, _body, _cc;
        private bool _isHtml, _isUrgent, _trackOpens;

        public Builder To(string address) { _to = address; return this; }
        public Builder Cc(string address) { _cc = address; return this; }
        public Builder Subject(string text) { _subject = text; return this; }
        public Builder HtmlBody(string html) { _body = html; _isHtml = true; return this; }
        public Builder TextBody(string text) { _body = text; _isHtml = false; return this; }
        public Builder Urgent() { _isUrgent = true; return this; }
        public Builder TrackOpens() { _trackOpens = true; return this; }

        public Email Build()
        {
            if (string.IsNullOrWhiteSpace(_to)) throw new InvalidOperationException("An email needs a recipient.");
            if (string.IsNullOrWhiteSpace(_subject)) throw new InvalidOperationException("An email needs a subject.");
            return new Email
            {
                To = _to, Subject = _subject, Body = _body ?? "", Cc = _cc,
                IsHtml = _isHtml, IsUrgent = _isUrgent, TrackOpens = _trackOpens,
            };
        }
    }
}

