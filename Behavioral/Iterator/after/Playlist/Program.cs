// Program.cs: show the play order, an A to Z view, and the play order again
var playlist = new Playlist();
Console.WriteLine($"Play order: {string.Join(", ", playlist)}");

ShowAToZ(playlist);
Console.WriteLine($"Play order: {string.Join(", ", playlist)}");
Console.WriteLine($"Backwards:  {string.Join(", ", playlist.Backwards())}");

// The screen gets only a way through the songs, not the playlist.
static void ShowAToZ(IEnumerable<string> songs) =>
    Console.WriteLine($"A to Z:     {string.Join(", ", songs.Order())}");

