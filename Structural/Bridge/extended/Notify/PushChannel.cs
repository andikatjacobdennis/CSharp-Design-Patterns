// PushChannel.cs: a new channel, and every kind of message can use it
class PushChannel : IChannel
{
    public void Deliver(string text) => Console.WriteLine($"PUSH   {text}");
}

