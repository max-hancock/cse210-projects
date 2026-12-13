using System;
using System.Collections.Generic;

public class Medley : Song
{
    private List<string> _songTitles;

    public Medley(string title, string key, int tempo, int durationSeconds,
        List<string> songTitles)
        : base(title, key, tempo, durationSeconds)
    {
        _songTitles = songTitles;
    }

    public void AddSongTitle(string title)
    {
        _songTitles.Add(title);
    }

    public override string GetDisplayText()
    {
        string songs = string.Join(" / ", _songTitles);
        return $"{GetTitle()} (Medley: {songs}) - Key: {GetKey()}, {GetTempo()} BPM, {GetFormattedDuration()}";
    }

    public override string GetSaveString()
    {
        string songs = string.Join(";", _songTitles);
        return $"Medley|{GetTitle()}|{GetKey()}|{GetTempo()}|{GetDuration()}|{songs}";
    }
}
