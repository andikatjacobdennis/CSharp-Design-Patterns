// DataImporter.cs: the steps, in one place
record Person(string Name, int Age);

abstract class DataImporter
{
    // The template method: the steps, always in this order.
    public void Import(string data)
    {
        foreach (var person in Read(data))
        {
            if (person.Age < 0)
            {
                Console.WriteLine($"  Skipped {person.Name}: age can't be negative");
                continue;
            }
            Console.WriteLine($"  Saved {person.Name}, {person.Age}");
        }
        Finished();
    }

    // The one step each importer must fill in.
    protected abstract IEnumerable<Person> Read(string data);

    // A hook: importers may override it, but don't have to.
    protected virtual void Finished() { }
}

