// Program.cs: show the play order, then an A to Z view
var playlist = new Playlist();
Console.WriteLine($"Play order: {string.Join(", ", playlist.Songs)}");

ShowAToZ(playlist);
Console.WriteLine($"Play order: {string.Join(", ", playlist.Songs)}");

static void ShowAToZ(Playlist playlist)
{
    playlist.Songs.Sort();
    Console.WriteLine($"A to Z:     {string.Join(", ", playlist.Songs)}");
}

