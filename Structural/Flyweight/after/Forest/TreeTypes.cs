// TreeTypes.cs: hands out one shared TreeType for each kind
static class TreeTypes
{
    private static readonly Dictionary<string, TreeType> _types = [];

    public static int Count => _types.Count;

    public static TreeType Get(string name)
    {
        if (!_types.TryGetValue(name, out var type))
        {
            type = new TreeType(name);
            _types[name] = type;
        }
        return type;
    }
}

