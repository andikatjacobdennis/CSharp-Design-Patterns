// Program.cs: the same two people, from a CSV file and a JSON file
Console.WriteLine("CSV:");
new CsvImporter().Import("""
    Asha,34
    Ben,-5
    """);

Console.WriteLine("JSON:");
new JsonImporter().Import("""[{"Name":"Asha","Age":34},{"Name":"Ben","Age":-5}]""");

