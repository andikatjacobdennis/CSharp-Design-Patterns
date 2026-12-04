// HighContrastTheme.cs: the high contrast family and its factory
class HighContrastButton : IButton
{
    public void Render() => Console.WriteLine("[ SAVE ]   high contrast button");
}

class HighContrastTextBox : ITextBox
{
    public void Render() => Console.WriteLine("[______]   high contrast text box");
}

class HighContrastThemeFactory : IThemeFactory
{
    public IButton CreateButton() => new HighContrastButton();
    public ITextBox CreateTextBox() => new HighContrastTextBox();
}

