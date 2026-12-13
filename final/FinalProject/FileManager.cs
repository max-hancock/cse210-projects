using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

// Handles saving and loading so Menu never has to touch files directly.
// Songs go in "<fileName>_songs.txt" and gigs go in "<fileName>_gigs.txt".
public class FileManager
{
    private string _fileName;

    public FileManager(string fileName)
    {
        _fileName = fileName;
    }

    public void SaveLibrary(SongLibrary library)
    {
        using (StreamWriter writer = new StreamWriter(_fileName + "_songs.txt"))
        {
            foreach (Song song in library.GetSongs())
            {
                // Polymorphism: each song knows how to save itself
                writer.WriteLine(song.GetSaveString());
            }
        }
    }

    public SongLibrary LoadLibrary()
    {
        SongLibrary library = new SongLibrary();
        string path = _fileName + "_songs.txt";
        if (!File.Exists(path))
        {
            return library;
        }

        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('|');
            if (parts.Length < 5)
            {
                continue;
            }

            string type = parts[0];
            string title = parts[1];
            string key = parts[2];
            int tempo = int.Parse(parts[3]);
            int duration = int.Parse(parts[4]);

            if (type == "OriginalSong")
            {
                library.AddSong(new OriginalSong(title, key, tempo, duration, parts[5], int.Parse(parts[6])));
            }
            else if (type == "CoverSong")
            {
                library.AddSong(new CoverSong(title, key, tempo, duration, parts[5]));
            }
            else if (type == "Medley")
            {
                List<string> titles = new List<string>();
                if (parts[5] != "")
                {
                    titles.AddRange(parts[5].Split(';'));
                }
                library.AddSong(new Medley(title, key, tempo, duration, titles));
            }
        }
        return library;
    }

    public void SaveGigs(List<Gig> gigs)
    {
        using (StreamWriter writer = new StreamWriter(_fileName + "_gigs.txt"))
        {
            foreach (Gig gig in gigs)
            {
                writer.WriteLine(gig.GetSaveString());
            }
        }
    }

    public List<Gig> LoadGigs(SongLibrary library)
    {
        List<Gig> gigs = new List<Gig>();
        string path = _fileName + "_gigs.txt";
        if (!File.Exists(path))
        {
            return gigs;
        }

        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('|');
            if (parts.Length < 6)
            {
                continue;
            }

            DateTime date = DateTime.ParseExact(parts[0], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Venue venue = new Venue(parts[1], parts[2], int.Parse(parts[3]));
            Setlist setlist = new Setlist(parts[4]);

            // Gigs store song titles, so look each one up in the library
            if (parts[5] != "")
            {
                foreach (string title in parts[5].Split(';'))
                {
                    foreach (Song song in library.GetSongs())
                    {
                        if (song.GetTitle() == title)
                        {
                            setlist.AddSong(song);
                            break;
                        }
                    }
                }
            }

            gigs.Add(new Gig(date, venue, setlist));
        }
        return gigs;
    }
}
