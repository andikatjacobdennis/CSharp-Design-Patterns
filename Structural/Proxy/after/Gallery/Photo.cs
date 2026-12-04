// Photo.cs: the real photo (only the interface is new)
class Photo : IPhoto
{
    public string Name { get; }

    public Photo(string name)
    {
        Name = name;
        Console.WriteLine($"  Loading full-size {name}...");
    }

    public void Show() => Console.WriteLine($"  Showing {Name}");
}

