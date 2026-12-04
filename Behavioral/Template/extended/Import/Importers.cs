// Importers.cs: each importer only knows how to read its format
// (simple CSV: one record per line, fields without quotes or commas)
using System.Globalization;
using System.Text.Json;

class CsvImporter : DataImporter
{
    protected override IEnumerable<Person> Read(string data)
    {
        var reader = new StringReader(data);
        while (reader.ReadLine() is { } line)
        {
            string[] parts = line.Split(',');
            // Read the number the same way on every computer, whatever its language settings.
            yield return new Person(parts[0], int.Parse(parts[1], CultureInfo.InvariantCulture));
        }
    }
}

class JsonImporter : DataImporter
{
    protected override IEnumerable<Person> Read(string data) =>
        JsonSerializer.Deserialize<List<Person>>(data)!;

    protected override void Finished() => Console.WriteLine("  (JSON import logged)");
}

