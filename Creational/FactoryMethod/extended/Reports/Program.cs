// Program.cs: the one place that picks an exporter
string[] rows = ["Month,Sales", "Jan,120", "Feb,135"];
string choice = args.Length > 0 ? args[0] : "markdown";

ReportExporter exporter = choice switch
{
    "csv" => new CsvExporter(),
    "html" => new HtmlExporter(),
    "markdown" => new MarkdownExporter(),
    _ => throw new ArgumentException($"Unknown format: {choice}"),
};

exporter.Export("sales", rows);

