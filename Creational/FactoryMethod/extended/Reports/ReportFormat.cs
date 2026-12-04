// ReportFormat.cs: what every format can do
interface IReportFormat
{
    string Extension { get; }
    string Write(string[] rows);
}

