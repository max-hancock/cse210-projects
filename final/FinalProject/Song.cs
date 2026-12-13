using System;
 
public abstract class Song
{
    private string _title;
    private string _key;
    private int _tempo;
    private int _durationSeconds;
 
    public Song(string title, string key, int tempo, int durationSeconds)
    {
        _title = title;
        _key = key;
        _tempo = tempo;
        _durationSeconds = durationSeconds;
    }
 
    public string GetTitle()
    {
        return _title;
    }
 
    public string GetKey()
    {
        return _key;
    }
 
    public int GetTempo()
    {
        return _tempo;
    }
 
    public int GetDuration()
    {
        return _durationSeconds;
    }
 
    public string GetFormattedDuration()
    {
        int minutes = _durationSeconds / 60;
        int seconds = _durationSeconds % 60;
        return $"{minutes}:{seconds:D2}";
    }
 
    public abstract string GetDisplayText();
 
    public abstract string GetSaveString();
}
 