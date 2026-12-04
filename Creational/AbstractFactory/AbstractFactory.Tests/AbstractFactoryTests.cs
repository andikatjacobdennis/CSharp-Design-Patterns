// AbstractFactoryTests.cs: a factory makes a whole family of controls, so one screen never mixes two themes
namespace AbstractFactory.Tests;

[TestClass]
public sealed class AbstractFactoryTests
{
    [TestMethod]
    [DataRow("Light", "light")]
    [DataRow("Dark", "dark")]
    [DataRow("HighContrast", "high contrast")]
    public void SettingsScreen_UsesControlsFromOneThemeOnly(string theme, string family)
    {
        string[] lines = Lesson.Capture(new SettingsScreen(Factory(theme)).Render).Split('\n');

        Assert.HasCount(3, lines);
        Assert.AreEqual("Settings", lines[0]);
        Assert.EndsWith($"   {family} text box", lines[1]);
        Assert.EndsWith($"   {family} button", lines[2]);
    }

    [TestMethod]
    public void EachFactory_MakesAMatchingButtonAndTextBox()
    {
        Assert.IsInstanceOfType<LightButton>(new LightThemeFactory().CreateButton());
        Assert.IsInstanceOfType<LightTextBox>(new LightThemeFactory().CreateTextBox());
        Assert.IsInstanceOfType<DarkButton>(new DarkThemeFactory().CreateButton());
        Assert.IsInstanceOfType<DarkTextBox>(new DarkThemeFactory().CreateTextBox());
        Assert.IsInstanceOfType<HighContrastButton>(new HighContrastThemeFactory().CreateButton());
        Assert.IsInstanceOfType<HighContrastTextBox>(new HighContrastThemeFactory().CreateTextBox());
    }

    private static IThemeFactory Factory(string theme) => theme switch
    {
        "Light" => new LightThemeFactory(),
        "Dark" => new DarkThemeFactory(),
        _ => new HighContrastThemeFactory(),
    };
}
