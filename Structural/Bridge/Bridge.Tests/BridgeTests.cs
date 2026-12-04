// BridgeTests.cs: message kinds and channels vary on their own, so a channel's rule applies to every kind
namespace Bridge.Tests;

[TestClass]
public sealed class BridgeTests
{
    private const string Text = "Order 1042 has shipped and arrives on Friday";

    [TestMethod]
    public void Sms_ShortensLongTextTo40Characters()
    {
        string sent = Lesson.Capture(() => new SmsChannel().Deliver(Text))["SMS    ".Length..];

        Assert.AreEqual(40, sent.Length);
        Assert.AreEqual(Text[..37] + "...", sent);
    }

    [TestMethod]
    public void Sms_LeavesShortTextAlone() =>
        Assert.AreEqual("SMS    Hi", Lesson.Capture(() => new SmsChannel().Deliver("Hi")));

    [TestMethod]
    public void EveryKindOfMessage_KeepsTheSmsLengthRule()
    {
        // The bug in the video: the reminder class for SMS forgot the length rule.
        var sms = new SmsChannel();
        foreach (Notification message in new Notification[] { new Alert(sms), new Reminder(sms) })
        {
            string line = Lesson.Capture(() => message.Send(Text));
            Assert.IsLessThanOrEqualTo("SMS    ".Length + 40, line.Length);
        }
    }

    [TestMethod]
    public void EachKind_AddsItsOwnPrefix()
    {
        var channel = new RecordingChannel();
        new Alert(channel).Send("disk full");
        new Reminder(channel).Send("stand-up at 10");

        CollectionAssert.AreEqual(new[] { "ALERT: disk full", "Reminder: stand-up at 10" }, channel.Delivered);
    }

    [TestMethod]
    public void ANewChannel_WorksWithEveryKind() =>
        Assert.AreEqual("PUSH   Reminder: Hi", Lesson.Capture(() => new Reminder(new PushChannel()).Send("Hi")));

    private sealed class RecordingChannel : IChannel
    {
        public List<string> Delivered { get; } = [];
        public void Deliver(string text) => Delivered.Add(text);
    }
}
