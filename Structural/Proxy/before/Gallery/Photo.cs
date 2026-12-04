// Photo.cs: a full-size photo (the log line stands in for really loading it)
class Photo
{
    public string Name { get; }

    public Photo(string name)
    {
        Name = name;
        Console.WriteLine($"  Loading full-size {name}...");
    }

    public void Show() => Console.WriteLine($"  Showing {Name}");
}

