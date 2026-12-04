// Program.cs: open an album of six photos, then look at the first one twice
var album = new List<IPhoto>();
for (int i = 1; i <= 6; i++)
    album.Add(new LazyPhoto($"beach-{i}.jpg"));

Console.WriteLine("Album open.");
album[0].Show();
album[0].Show();

