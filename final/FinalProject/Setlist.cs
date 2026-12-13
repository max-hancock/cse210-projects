using System;

public class Setlist
{
    private string _name;
    private List<Song> _songs;

    public Setlist(string name)
    {
        _name = name;
        _songs = new List<Song>();
    }

    public string GetName()
    {
        return _name;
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

    public void MoveSong(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= _songs.Count || toIndex < 0 || toIndex >= _songs.Count)
        {
            return;
        }

        Song song = _songs[fromIndex];
        _songs.RemoveAt(fromIndex);
        _songs.Insert(toIndex, song);
    }

    public List<Song> GetSongs()
    {
        return _songs;
    }

    public int GetTotalDuration()
    {
        int total = 0;
        foreach (Song song in _songs)
        {
            total += song.GetDuration();
        }
        return total;
    }

    public void Display()
    {
        Console.WriteLine($"Setlist: {_name}");
        if (_songs.Count == 0)
        {
            Console.WriteLine("  (no songs yet)");
        }
        for (int i = 0; i < _songs.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_songs[i].GetDisplayText()}");
        }

        int total = GetTotalDuration();
        Console.WriteLine($"Total time: {total / 60}:{total % 60:D2}");
    }
}
