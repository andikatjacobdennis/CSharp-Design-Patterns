// Program.cs: the same two people, from both formats
Console.WriteLine("CSV:");
new CsvImporter().Import("""
    Asha,34
    Ben,-5
    """);

Console.WriteLine("JSON:");
new JsonImporter().Import("""[{"Name":"Asha","Age":34},{"Name":"Ben","Age":-5}]""");

