// Program.cs: the user picks a light theme
var settingsPage = new SettingsPage();
var header = new Header();

settingsPage.ChooseTheme("Light");
header.Render();

