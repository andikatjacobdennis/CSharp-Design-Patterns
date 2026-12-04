// TemplateMethodTests.cs: the base class owns the steps and the check, so every importer skips a bad record
namespace TemplateMethod.Tests;

[TestClass]
public sealed class TemplateMethodTests
{
    [TestMethod]
    [DataRow("CSV")]
    [DataRow("JSON")]
    [DataRow("XML")]
    public void EveryImporter_SavesTheGoodRecord_AndSkipsANegativeAge(string format)
    {
        // The bug in the video: the CSV import skipped a negative age, but the JSON import saved it.
        string[] lines = Lesson.Capture(() => Import(format)).Split('\n');

        Assert.AreEqual("  Saved Asha, 34", lines[0]);
        Assert.AreEqual("  Skipped Ben: age can't be negative", lines[1]);
    }

    [TestMethod]
    public void OnlyTheJsonImporter_UsesTheFinishedHook()
    {
        Assert.EndsWith("  (JSON import logged)", Lesson.Capture(() => Import("JSON")));
        Assert.HasCount(2, Lesson.Capture(() => Import("CSV")).Split('\n'));
        Assert.HasCount(2, Lesson.Capture(() => Import("XML")).Split('\n'));
    }

    private static void Import(string format)
    {
        switch (format)
        {
            case "CSV": new CsvImporter().Import("Asha,34\nBen,-5"); break;
            case "JSON": new JsonImporter().Import("""[{"Name":"Asha","Age":34},{"Name":"Ben","Age":-5}]"""); break;
            default: new XmlImporter().Import("""<people><person name="Asha" age="34"/><person name="Ben" age="-5"/></people>"""); break;
        }
    }
}
