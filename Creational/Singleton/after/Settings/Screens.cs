// Screens.cs: both screens use the one instance
class SettingsPage
{
    private readonly AppSettings _settings = AppSettings.Instance;

    public void ChooseTheme(string theme)
    {
        _settings.Theme = theme;
        Console.WriteLine($"Settings page: theme set to {theme}");
    }
}

class Header
{
    private readonly AppSettings _settings = AppSettings.Instance;

    public void Render() => Console.WriteLine($"Header: drawn in {_settings.Theme}");
}

