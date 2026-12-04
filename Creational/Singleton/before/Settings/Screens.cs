// Screens.cs: two screens that use the settings
class SettingsPage
{
    private readonly AppSettings _settings = new();

    public void ChooseTheme(string theme)
    {
        _settings.Theme = theme;
        Console.WriteLine($"Settings page: theme set to {theme}");
    }
}

class Header
{
    private readonly AppSettings _settings = new();

    public void Render() => Console.WriteLine($"Header: drawn in {_settings.Theme}");
}

