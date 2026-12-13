using System;
 
public class OriginalSong : Song
{
    private string _writer;
    private int _yearWritten;
 
    public OriginalSong(string title, string key, int tempo, int durationSeconds,
        string writer, int yearWritten)
        : base(title, key, tempo, durationSeconds)
    {
        _writer = writer;
        _yearWritten = yearWritten;
    }
 
    public override string GetDisplayText()
    {
        return $"{GetTitle()} (Original by {_writer}, {_yearWritten}) - Key: {GetKey()}, {GetTempo()} BPM, {GetFormattedDuration()}";
    }
 
    public override string GetSaveString()
    {

        return $"OriginalSong|{GetTitle()}|{GetKey()}|{GetTempo()}|{GetDuration()}|{_writer}|{_yearWritten}";
    }
}
 