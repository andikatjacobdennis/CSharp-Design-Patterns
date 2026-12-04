// Importers.cs: two importers, each with its own copy of the steps
// (simple CSV: one record per line, fields without quotes or commas)
using System.Globalization;
using System.Text.Json;

record Person(string Name, int Age);

class CsvImporter
{
    public void Import(string data)
    {
        var reader = new StringReader(data);
        while (reader.ReadLine() is { } line)
        {
            string[] parts = line.Split(',');
            // Read the number the same way on every computer, whatever its language settings.
            var person = new Person(parts[0], int.Parse(parts[1], CultureInfo.InvariantCulture));
            if (person.Age < 0)
            {
                Console.WriteLine($"  Skipped {person.Name}: age can't be negative");
                continue;
            }
            Console.WriteLine($"  Saved {person.Name}, {person.Age}");
        }
    }
}

class JsonImporter
{
    public void Import(string data)
    {
        foreach (var person in JsonSerializer.Deserialize<List<Person>>(data)!)
            Console.WriteLine($"  Saved {person.Name}, {person.Age}");
    }
}

