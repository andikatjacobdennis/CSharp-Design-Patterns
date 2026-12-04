// Program.cs: the one place that picks the theme
string choice = args.Length > 0 ? args[0] : "Dark";

IThemeFactory theme = choice == "Light" ? new LightThemeFactory() : new DarkThemeFactory();

new SettingsScreen(theme).Render();

