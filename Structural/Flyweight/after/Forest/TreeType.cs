// TreeType.cs: what every tree of one kind shares (the flyweight)
sealed class TreeType(string name)
{
    public string Name => name;
    public ReadOnlyMemory<byte> Texture { get; } = new byte[50 * 1024]; // loaded once, never changed
}

