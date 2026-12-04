// Lesson.cs: helpers every lesson's tests share. They capture what the code writes to the console, and run a
// version of a lesson's program (before, after or extended) the way the video does.
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.RegularExpressions;

// The tests swap the console's output and the current folder, so they run one at a time.
[assembly: DoNotParallelize]

static class Lesson
{
    // Runs the code, and returns what it wrote to the console. Numbers print in one format (a decimal point, commas
    // between thousands), so the result is the same on any computer.
    public static string Capture(Action action)
    {
        TextWriter original = Console.Out;
        CultureInfo originalCulture = CultureInfo.CurrentCulture;
        using var output = new StringWriter();
        Console.SetOut(output);
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        try { action(); }
        finally
        {
            Console.SetOut(original);
            CultureInfo.CurrentCulture = originalCulture;
        }
        return Tidy(output.ToString());
    }

    // Runs one version of the lesson's program with the given arguments (as "dotnet run -- args" does), in an empty
    // folder, and returns what it printed.
    public static string Run(string version, params string[] args)
    {
        string project = Metadata("Project");
        string dll = Path.Combine(Metadata("LessonFolder"), version, project, "bin", Metadata("Configuration"), "net8.0", project + ".dll");
        var context = new AssemblyLoadContext(version, isCollectible: true);
        string folder = Directory.CreateTempSubdirectory("lesson-").FullName;
        string originalFolder = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = folder;
            MethodInfo main = context.LoadFromAssemblyPath(dll).EntryPoint!;
            return Capture(() => main.Invoke(null, main.GetParameters().Length == 0 ? null : [args]));
        }
        finally
        {
            Environment.CurrentDirectory = originalFolder;
            context.Unload();
            Directory.Delete(folder, recursive: true);
        }
    }

    // Checks the printed text line by line. {number} in the expected text stands for any number.
    public static void AssertPrints(string expected, string actual)
    {
        string pattern = "^" + Regex.Escape(Tidy(expected)).Replace(Regex.Escape("{number}"), @"[\d.,]+") + "$";
        if (!Regex.IsMatch(actual, pattern))
            Assert.AreEqual(Tidy(expected), actual);
    }

    // The same text on every computer: one kind of line ending, no spaces at the ends of lines or blank lines at the end.
    private static string Tidy(string text) =>
        string.Join("\n", text.Replace("\r", "").Split('\n').Select(line => line.TrimEnd())).TrimEnd();

    private static string Metadata(string key) =>
        typeof(Lesson).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == key).Value!;
}
