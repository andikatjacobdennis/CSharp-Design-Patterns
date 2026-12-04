// Program.cs: the one place that picks the theme
string choice = args.Length > 0 ? args[0] : "Dark";

// Anything not listed keeps the dark theme, as before.
IThemeFactory theme = choice switch
{
    "Light" => new LightThemeFactory(),
    "HighContrast" => new HighContrastThemeFactory(),
    _ => new DarkThemeFactory(),
};

new SettingsScreen(theme).Render();

