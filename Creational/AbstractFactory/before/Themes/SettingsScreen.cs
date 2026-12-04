// SettingsScreen.cs: this screen picks its own controls
class SettingsScreen(string theme)
{
    public void Render()
    {
        IButton button;
        ITextBox textBox;
        if (theme == "Light")
        {
            button = new LightButton();
            textBox = new LightTextBox();
        }
        else
        {
            button = new DarkButton();
            textBox = new LightTextBox();
        }

        Console.WriteLine("Settings");
        textBox.Render();
        button.Render();
    }
}

