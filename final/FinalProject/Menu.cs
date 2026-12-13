using System;
using System.Collections.Generic;
using System.Globalization;
 
public class Menu
{
    private SongLibrary _library;
    private List<Gig> _gigs;
    private FileManager _fileManager;
 
    public Menu()
    {
        _fileManager = new FileManager("setlist_data");
        _library = _fileManager.LoadLibrary();
        _gigs = _fileManager.LoadGigs(_library);
    }
 
    public void Run()
    {
        Console.WriteLine("Welcome to the Setlist Manager!");
        Console.WriteLine($"Loaded {_library.GetSongs().Count} songs and {_gigs.Count} gigs.");
        Console.WriteLine();
 
        string choice = "";
        while (choice != "7")
        {
            DisplayOptions();
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();
            Console.WriteLine();
 
            if (choice == "1")
            {
                AddSongToLibrary();
            }
            else if (choice == "2")
            {
                _library.DisplayAll();
            }
            else if (choice == "3")
            {
                CreateGig();
            }
            else if (choice == "4")
            {
                BuildSetlist();
            }
            else if (choice == "5")
            {
                if (_gigs.Count == 0)
                {
                    Console.WriteLine("No gigs yet.");
                }
                foreach (Gig gig in _gigs)
                {
                    Console.WriteLine(gig.GetSummary());
                    Console.WriteLine($"Venue: {gig.GetVenue().GetDisplayText()}");
                    gig.GetSetlist().Display();
                    Console.WriteLine();
                }
            }
            else if (choice == "6")
            {
                _fileManager.SaveLibrary(_library);
                _fileManager.SaveGigs(_gigs);
                Console.WriteLine("Saved.");
            }
            else if (choice != "7")
            {
                Console.WriteLine("That is not a valid choice.");
            }
            Console.WriteLine();
        }
        Console.WriteLine("Goodbye!");
    }
 
    private void DisplayOptions()
    {
        Console.WriteLine("Menu Options:");
        Console.WriteLine("  1. Add a song to the library");
        Console.WriteLine("  2. View the song library");
        Console.WriteLine("  3. Create a gig");
        Console.WriteLine("  4. Build a setlist for a gig");
        Console.WriteLine("  5. View gigs");
        Console.WriteLine("  6. Save");
        Console.WriteLine("  7. Quit");
    }
 
    private void AddSongToLibrary()
    {
        Console.Write("Is it an (1) original, (2) cover or (3) medley? ");
        string type = Console.ReadLine();
 
        Console.Write("Title: ");
        string title = Console.ReadLine();
        Console.Write("Key: ");
        string key = Console.ReadLine();
        int tempo = ReadInt("Tempo (BPM): ");
        int duration = ReadInt("Length in seconds: ");
 
        Song song;
        if (type == "1")
        {
            Console.Write("Writer: ");
            string writer = Console.ReadLine();
            int year = ReadInt("Year written: ");
            song = new OriginalSong(title, key, tempo, duration, writer, year);
        }
        else if (type == "2")
        {
            Console.Write("Original artist: ");
            string artist = Console.ReadLine();
            song = new CoverSong(title, key, tempo, duration, artist);
        }
        else if (type == "3")
        {
            Medley medley = new Medley(title, key, tempo, duration, new List<string>());
            Console.WriteLine("Enter the songs in the medley one at a time (blank line to finish).");
            string part = "start";
            while (part != "")
            {
                Console.Write("Song: ");
                part = Console.ReadLine();
                if (part != "")
                {
                    medley.AddSongTitle(part);
                }
            }
            song = medley;
        }
        else
        {
            Console.WriteLine("That is not a valid song type.");
            return;
        }
 
        _library.AddSong(song);
        Console.WriteLine($"Added: {song.GetDisplayText()}");
    }
 
    private void BuildSetlist()
    {
        if (_gigs.Count == 0)
        {
            Console.WriteLine("Create a gig first.");
            return;
        }
 
        for (int i = 0; i < _gigs.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_gigs[i].GetSummary()}");
        }
        int gigNumber = ReadInt("Which gig? ");
        if (gigNumber < 1 || gigNumber > _gigs.Count)
        {
            Console.WriteLine("That gig does not exist.");
            return;
        }
        Setlist setlist = _gigs[gigNumber - 1].GetSetlist();
 
        string choice = "";
        while (choice != "4")
        {
            Console.WriteLine();
            setlist.Display();
            Console.WriteLine();
            Console.WriteLine("  1. Add a song from the library");
            Console.WriteLine("  2. Remove a song");
            Console.WriteLine("  3. Move a song");
            Console.WriteLine("  4. Done");
            Console.Write("Choice: ");
            choice = Console.ReadLine();
 
            if (choice == "1")
            {
                _library.DisplayAll();
                Song song = _library.GetSong(ReadInt("Song number: ") - 1);
                if (song != null)
                {
                    setlist.AddSong(song);
                }
                else
                {
                    Console.WriteLine("That song does not exist.");
                }
            }
            else if (choice == "2")
            {
                setlist.RemoveSong(ReadInt("Song number to remove: ") - 1);
            }
            else if (choice == "3")
            {
                int from = ReadInt("Move song number: ");
                int to = ReadInt("To position: ");
                setlist.MoveSong(from - 1, to - 1);
            }
        }
    }
 
    private void CreateGig()
    {
        DateTime date;
        Console.Write("Date (yyyy-mm-dd): ");
        while (!DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
        {
            Console.Write("Please use the format yyyy-mm-dd: ");
        }
 
        Console.Write("Venue name: ");
        string venueName = Console.ReadLine();
        Console.Write("City: ");
        string city = Console.ReadLine();
        int capacity = ReadInt("Capacity: ");
        Console.Write("Setlist name: ");
        string setlistName = Console.ReadLine();
 
        Venue venue = new Venue(venueName, city, capacity);
        Gig gig = new Gig(date, venue, new Setlist(setlistName));
        _gigs.Add(gig);
        Console.WriteLine($"Created gig: {gig.GetSummary()}");
        Console.WriteLine("Use option 4 to add songs to its setlist.");
    }
 
    private int ReadInt(string prompt)
    {
        Console.Write(prompt);
        int number;
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Please enter a number: ");
        }
        return number;
    }
}
 