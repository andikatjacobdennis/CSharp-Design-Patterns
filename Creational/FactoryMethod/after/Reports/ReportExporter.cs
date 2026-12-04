// ReportExporter.cs: the export steps, and one method subclasses fill in
abstract class ReportExporter
{
    // The factory method: each subclass decides which format to create.
    protected abstract IReportFormat CreateFormat();

    public void Export(string name, string[] rows)
    {
        IReportFormat format = CreateFormat();
        string path = name + format.Extension;
        File.WriteAllText(path, format.Write(rows));
        Console.WriteLine($"Saved {path}:");
        Console.WriteLine(File.ReadAllText(path));
    }
}

