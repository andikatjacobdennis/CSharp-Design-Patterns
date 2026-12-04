// LightTheme.cs: the light family and its factory
class LightButton : IButton
{
    public void Render() => Console.WriteLine("[ Save ]   light button");
}

class LightTextBox : ITextBox
{
    public void Render() => Console.WriteLine("[______]   light text box");
}

class LightThemeFactory : IThemeFactory
{
    public IButton CreateButton() => new LightButton();
    public ITextBox CreateTextBox() => new LightTextBox();
}

