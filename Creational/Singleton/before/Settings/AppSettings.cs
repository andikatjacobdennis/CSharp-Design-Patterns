// AppSettings.cs: the app's settings (loading from disk is simulated)
class AppSettings
{
    public string Theme { get; set; }

    public AppSettings()
    {
        // Simulated: a real app would read a file here.
        Console.WriteLine("Loading settings from disk...");
        Theme = "Dark";
    }
}

