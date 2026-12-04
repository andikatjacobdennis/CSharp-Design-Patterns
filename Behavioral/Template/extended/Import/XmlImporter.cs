// XmlImporter.cs: a new format, and only how to read it
using System.Xml.Linq;

class XmlImporter : DataImporter
{
    protected override IEnumerable<Person> Read(string data) =>
        XElement.Parse(data).Elements("person")
            .Select(e => new Person((string)e.Attribute("name")!, (int)e.Attribute("age")!));
}

