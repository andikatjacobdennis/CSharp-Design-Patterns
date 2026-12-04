// Program.cs: the same two people, from three formats
Console.WriteLine("CSV:");
new CsvImporter().Import("""
    Asha,34
    Ben,-5
    """);

Console.WriteLine("JSON:");
new JsonImporter().Import("""[{"Name":"Asha","Age":34},{"Name":"Ben","Age":-5}]""");

Console.WriteLine("XML:");
new XmlImporter().Import("""<people><person name="Asha" age="34"/><person name="Ben" age="-5"/></people>""");

