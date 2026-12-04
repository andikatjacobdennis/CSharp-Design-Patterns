// SingletonTests.cs: there is only ever one AppSettings, so every screen sees the same theme
namespace Singleton.Tests;

[TestClass]
public sealed class SingletonTests
{
    [TestMethod]
    public void Instance_IsTheSameObjectEveryTime() =>
        Assert.AreSame(AppSettings.Instance, AppSettings.Instance);

    [TestMethod]
    public void Header_DrawsTheThemeChosenOnTheSettingsPage()
    {
        var settingsPage = new SettingsPage();
        var header = new Header();
        Lesson.Capture(() => settingsPage.ChooseTheme("Light"));

        Assert.AreEqual("Header: drawn in Light", Lesson.Capture(header.Render));
    }

    [TestMethod]
    public void NoOtherClass_CanCreateItsOwnCopy() =>
        Assert.IsEmpty(typeof(AppSettings).GetConstructors(), "AppSettings should have no public constructor.");
}
