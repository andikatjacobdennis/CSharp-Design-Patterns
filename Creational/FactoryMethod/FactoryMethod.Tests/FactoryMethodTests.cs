// FactoryMethodTests.cs: each exporter creates its own format, and the export steps are the same for all of them
namespace FactoryMethod.Tests;

[TestClass]
public sealed class FactoryMethodTests
{
    private static readonly string[] Rows = ["Month,Sales", "Jan,120", "Feb,135"];
    private static readonly string NL = Environment.NewLine;

    [TestMethod]
    public void CsvFormat_WritesTheRowsAsTheyAre()
    {
        var csv = new CsvFormat();

        Assert.AreEqual(".csv", csv.Extension);
        Assert.AreEqual($"Month,Sales{NL}Jan,120{NL}Feb,135", csv.Write(Rows));
    }

    [TestMethod]
    public void MarkdownFormat_WritesATableWithAHeaderLine()
    {
        var markdown = new MarkdownFormat();

        Assert.AreEqual(".md", markdown.Extension);
        Assert.AreEqual($"| Month | Sales |{NL}| --- | --- |{NL}| Jan | 120 |{NL}| Feb | 135 |", markdown.Write(Rows));
    }

    [TestMethod]
    public void HtmlFormat_WritesATableRowForEachRow()
    {
        var html = new HtmlFormat();

        Assert.AreEqual(".html", html.Extension);
        Assert.AreEqual(
            $"<table>{NL}  <tr><td>Month</td><td>Sales</td></tr>{NL}  <tr><td>Jan</td><td>120</td></tr>{NL}  <tr><td>Feb</td><td>135</td></tr>{NL}</table>",
            html.Write(Rows));
    }

    [TestMethod]
    [DataRow("csv", "sales.csv")]
    [DataRow("markdown", "sales.md")]
    [DataRow("html", "sales.html")]
    public void EachExporter_SavesAFileInTheFormatItCreates(string choice, string file)
    {
        ReportExporter exporter = choice switch
        {
            "csv" => new CsvExporter(),
            "markdown" => new MarkdownExporter(),
            _ => new HtmlExporter(),
        };
        string folder = Directory.CreateTempSubdirectory("reports-").FullName;
        string original = Environment.CurrentDirectory;
        try
        {
            Environment.CurrentDirectory = folder;
            string printed = Lesson.Capture(() => exporter.Export("sales", Rows));

            Assert.IsTrue(File.Exists(file), $"{file} was not saved.");
            Assert.StartsWith($"Saved {file}:", printed);
        }
        finally
        {
            Environment.CurrentDirectory = original;
            Directory.Delete(folder, recursive: true);
        }
    }
}
