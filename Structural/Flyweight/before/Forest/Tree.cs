// Tree.cs: every tree loads its own texture
class Tree(int x, int y, string kind)
{
    public int X => x;
    public int Y => y;
    public string Kind => kind;
    public byte[] Texture { get; } = new byte[50 * 1024]; // a 50 KB picture of this kind of tree
}

