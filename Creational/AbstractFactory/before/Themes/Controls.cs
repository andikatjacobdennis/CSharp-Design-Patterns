// Controls.cs: a button and a text box, light and dark
interface IButton
{
    void Render();
}

interface ITextBox
{
    void Render();
}

class LightButton : IButton
{
    public void Render() => Console.WriteLine("[ Save ]   light button");
}

class LightTextBox : ITextBox
{
    public void Render() => Console.WriteLine("[______]   light text box");
}

class DarkButton : IButton
{
    public void Render() => Console.WriteLine("[ Save ]   dark button");
}

class DarkTextBox : ITextBox
{
    public void Render() => Console.WriteLine("[______]   dark text box");
}

