using System;
 
public class CoverSong : Song
{
    private string _originalArtist;
 
    public CoverSong(string title, string key, int tempo, int durationSeconds,
        string originalArtist)
        : base(title, key, tempo, durationSeconds)
    {
        _originalArtist = originalArtist;
    }
 
    public override string GetDisplayText()
    {
        return $"{GetTitle()} (Cover of {_originalArtist}) - Key: {GetKey()}, {GetTempo()} BPM, {GetFormattedDuration()}";
    }
 
    public override string GetSaveString()
    {
        return $"CoverSong|{GetTitle()}|{GetKey()}|{GetTempo()}|{GetDuration()}|{_originalArtist}";
    }
}
 