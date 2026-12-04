// Program.cs: start the app with a theme
string theme = args.Length > 0 ? args[0] : "Dark";

new SettingsScreen(theme).Render();

