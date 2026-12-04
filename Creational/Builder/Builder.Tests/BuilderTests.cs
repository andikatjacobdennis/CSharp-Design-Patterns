// BuilderTests.cs: each step sets one named value, and Build refuses an email that isn't complete
namespace Builder.Tests;

[TestClass]
public sealed class BuilderTests
{
    [TestMethod]
    public void HtmlBody_MakesItHtml_AndNothingElse()
    {
        // The bug in the video: two swapped bools sent the newsletter as urgent plain text.
        Email newsletter = new Email.Builder().To("team@example.com").Subject("March news").HtmlBody("<h1>Hello!</h1>").Build();

        Assert.IsTrue(newsletter.IsHtml);
        Assert.IsFalse(newsletter.IsUrgent);
        Assert.IsFalse(newsletter.TrackOpens);
        Assert.IsNull(newsletter.Cc);
    }

    [TestMethod]
    public void EachStep_SetsOnlyItsOwnValue()
    {
        Email reminder = new Email.Builder()
            .To("ops@example.com")
            .Cc("lead@example.com")
            .Subject("Server patch tonight")
            .TextBody("Please log off by 10 pm.")
            .TrackOpens()
            .Build();

        Assert.AreEqual("ops@example.com", reminder.To);
        Assert.AreEqual("lead@example.com", reminder.Cc);
        Assert.AreEqual("Server patch tonight", reminder.Subject);
        Assert.AreEqual("Please log off by 10 pm.", reminder.Body);
        Assert.IsFalse(reminder.IsHtml);
        Assert.IsFalse(reminder.IsUrgent);
        Assert.IsTrue(reminder.TrackOpens);
    }

    [TestMethod]
    public void TextBody_AfterHtmlBody_IsPlainText()
    {
        Email email = new Email.Builder().To("a@example.com").Subject("Hi").HtmlBody("<b>Hi</b>").TextBody("Hi").Build();

        Assert.IsFalse(email.IsHtml);
        Assert.AreEqual("Hi", email.Body);
    }

    [TestMethod]
    public void Build_WithoutARecipient_Refuses()
    {
        var error = Assert.ThrowsExactly<InvalidOperationException>(() => new Email.Builder().Subject("No one to send to").Build());

        Assert.AreEqual("An email needs a recipient.", error.Message);
    }

    [TestMethod]
    public void Build_WithoutASubject_Refuses()
    {
        var error = Assert.ThrowsExactly<InvalidOperationException>(() => new Email.Builder().To("a@example.com").Build());

        Assert.AreEqual("An email needs a subject.", error.Message);
    }
}
