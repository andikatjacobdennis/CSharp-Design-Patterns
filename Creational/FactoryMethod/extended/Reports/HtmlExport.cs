// HtmlExport.cs: a new format, added without editing any existing format or exporter
class HtmlFormat : IReportFormat
{
    public string Extension => ".html";

    public string Write(string[] rows) =>
        string.Join(Environment.NewLine, rows
            .Select(r => "  <tr><td>" + r.Replace(",", "</td><td>") + "</td></tr>")
            .Prepend("<table>")
            .Append("</table>"));
}

class HtmlExporter : ReportExporter
{
    protected override IReportFormat CreateFormat() => new HtmlFormat();
}

