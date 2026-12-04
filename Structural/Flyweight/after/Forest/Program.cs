// Program.cs: plant a forest of 2,000 trees
string[] kinds = ["Oak", "Pine", "Birch"];
var forest = new List<Tree>();
for (int i = 0; i < 2_000; i++)
    forest.Add(new Tree(i % 50, i / 50, TreeTypes.Get(kinds[i % 3])));

Console.WriteLine($"Trees:           {forest.Count:N0}");
Console.WriteLine($"Texture buffers: {forest.Select(t => t.Type.Texture).Distinct().Count():N0}");
Console.WriteLine($"Managed heap on this run: {GC.GetTotalMemory(true) / 1024.0 / 1024.0:0.0} MB");
GC.KeepAlive(forest);

