// ReportExporter.cs: one class that knows every format
class ReportExporter
{
    public void Export(string format, string[] rows)
    {
        string content = format switch
        {
            "csv" => string.Join(Environment.NewLine, rows),
            "markdown" => MarkdownTable(rows),
            _ => throw new ArgumentException($"Unknown format: {format}"),
        };

        string extension = format switch
        {
            "csv" => ".csv",
            _ => ".txt",
        };

        string path = "sales" + extension;
        File.WriteAllText(path, content);
        Console.WriteLine($"Saved {path}:");
        Console.WriteLine(File.ReadAllText(path));
    }

    private static string MarkdownTable(string[] rows)
    {
        var lines = rows.Select(r => "| " + r.Replace(",", " | ") + " |").ToList();
        lines.Insert(1, "| " + string.Join(" | ", rows[0].Split(',').Select(_ => "---")) + " |");
        return string.Join(Environment.NewLine, lines);
    }
}

