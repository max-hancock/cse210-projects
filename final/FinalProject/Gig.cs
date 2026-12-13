using System;

public class Gig
{
    private DateTime _date;
    private Venue _venue;
    private Setlist _setlist;

    public Gig(DateTime date, Venue venue, Setlist setlist)
    {
        _date = date;
        _venue = venue;
        _setlist = setlist;
    }

    public DateTime GetDate()
    {
        return _date;
    }

    public Venue GetVenue()
    {
        return _venue;
    }

    public Setlist GetSetlist()
    {
        return _setlist;
    }

    public string GetSummary()
    {
        int total = _setlist.GetTotalDuration();
        int count = _setlist.GetSongs().Count;
        return $"{_date:yyyy-MM-dd} at {_venue.GetName()}, {_venue.GetCity()} - \"{_setlist.GetName()}\" ({count} songs, {total / 60}:{total % 60:D2})";
    }

    public string GetSaveString()
    {
        List<string> titles = new List<string>();
        foreach (Song song in _setlist.GetSongs())
        {
            titles.Add(song.GetTitle());
        }
        return $"{_date:yyyy-MM-dd}|{_venue.GetSaveString()}|{_setlist.GetName()}|{string.Join(";", titles)}";
    }
}
