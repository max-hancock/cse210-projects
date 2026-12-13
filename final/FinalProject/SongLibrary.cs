using System;

public class SongLibrary
{
    private List<Song> _songs;

    public SongLibrary()
    {
        _songs = new List<Song>();
    }

    public void AddSong(Song song)
    {
        _songs.Add(song);
    }

    public void RemoveSong(int index)
    {
        if (index >= 0 && index < _songs.Count)
        {
            _songs.RemoveAt(index);
        }
    }

    public Song GetSong(int index)
    {
        if (index >= 0 && index < _songs.Count)
        {
            return _songs[index];
        }
        return null;
    }

    public List<Song> GetSongs()
    {
        return _songs;
    }

    public void DisplayAll()
    {
        if (_songs.Count == 0)
        {
            Console.WriteLine("The library is empty.");
            return;
        }

        Console.WriteLine("Song Library:");
        for (int i = 0; i < _songs.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_songs[i].GetDisplayText()}");
        }
    }
}
