// Interfaces.cs: the products and the factory
interface IButton
{
    void Render();
}

interface ITextBox
{
    void Render();
}

interface IThemeFactory
{
    IButton CreateButton();
    ITextBox CreateTextBox();
}

