// Program.cs: open an album of six photos, then look at the first one
var album = new List<Photo>();
for (int i = 1; i <= 6; i++)
    album.Add(new Photo($"beach-{i}.jpg"));

Console.WriteLine("Album open.");
album[0].Show();

