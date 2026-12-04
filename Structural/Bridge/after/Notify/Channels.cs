// Channels.cs: how a message is delivered
interface IChannel
{
    void Deliver(string text);
}

class EmailChannel : IChannel
{
    public void Deliver(string text) => Console.WriteLine($"EMAIL  {text}");
}

class SmsChannel : IChannel
{
    private const int Limit = 40;

    public void Deliver(string text) =>
        Console.WriteLine($"SMS    {(text.Length <= Limit ? text : text[..(Limit - 3)] + "...")}");
}


