// Formats.cs: one class for each format
class CsvFormat : IReportFormat
{
    public string Extension => ".csv";
    public string Write(string[] rows) => string.Join(Environment.NewLine, rows);
}

class MarkdownFormat : IReportFormat
{
    public string Extension => ".md";

    public string Write(string[] rows)
    {
        var lines = rows.Select(r => "| " + r.Replace(",", " | ") + " |").ToList();
        lines.Insert(1, "| " + string.Join(" | ", rows[0].Split(',').Select(_ => "---")) + " |");
        return string.Join(Environment.NewLine, lines);
    }
}

