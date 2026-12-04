// Exporters.cs: each exporter picks its format
class CsvExporter : ReportExporter
{
    protected override IReportFormat CreateFormat() => new CsvFormat();
}

class MarkdownExporter : ReportExporter
{
    protected override IReportFormat CreateFormat() => new MarkdownFormat();
}

