// AppSettings.cs: one shared copy of the settings
sealed class AppSettings
{
    private static readonly Lazy<AppSettings> _instance = new(() => new AppSettings());

    public static AppSettings Instance => _instance.Value;

    public string Theme { get; set; }

    private AppSettings()
    {
        // Simulated: a real app would read a file here.
        Console.WriteLine("Loading settings from disk...");
        Theme = "Dark";
    }
}

