// Notifications.cs: what kind of message it is
abstract class Notification(IChannel channel)
{
    protected IChannel Channel { get; } = channel;

    public abstract void Send(string text);
}

class Alert(IChannel channel) : Notification(channel)
{
    public override void Send(string text) => Channel.Deliver($"ALERT: {text}");
}

class Reminder(IChannel channel) : Notification(channel)
{
    public override void Send(string text) => Channel.Deliver($"Reminder: {text}");
}

