// DarkTheme.cs: the dark family and its factory
class DarkButton : IButton
{
    public void Render() => Console.WriteLine("[ Save ]   dark button");
}

class DarkTextBox : ITextBox
{
    public void Render() => Console.WriteLine("[______]   dark text box");
}

class DarkThemeFactory : IThemeFactory
{
    public IButton CreateButton() => new DarkButton();
    public ITextBox CreateTextBox() => new DarkTextBox();
}

