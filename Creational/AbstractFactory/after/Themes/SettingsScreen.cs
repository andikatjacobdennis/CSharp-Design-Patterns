// SettingsScreen.cs: knows only the interfaces
class SettingsScreen
{
    private readonly IButton _button;
    private readonly ITextBox _textBox;

    public SettingsScreen(IThemeFactory theme)
    {
        _button = theme.CreateButton();
        _textBox = theme.CreateTextBox();
    }

    public void Render()
    {
        Console.WriteLine("Settings");
        _textBox.Render();
        _button.Render();
    }
}

