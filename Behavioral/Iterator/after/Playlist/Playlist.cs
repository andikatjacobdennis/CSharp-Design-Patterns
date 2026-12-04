// Playlist.cs: songs can be walked through, in more than one way
using System.Collections;

class Playlist : IEnumerable<string>
{
    private readonly List<string> _songs = ["Sunrise", "Intro", "Night drive", "Afterglow"];

    public void Add(string song) => _songs.Add(song);

    // The default way through: the play order.
    public IEnumerator<string> GetEnumerator()
    {
        foreach (string song in _songs)
            yield return song;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Another way through, without changing anything.
    public IEnumerable<string> Backwards()
    {
        for (int i = _songs.Count - 1; i >= 0; i--)
            yield return _songs[i];
    }
}

