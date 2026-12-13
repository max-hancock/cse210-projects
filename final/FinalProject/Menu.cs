using System;
using System.Collections.Generic;

public class Menu
{
    private SongLibrary _library;
    private List<Gig> _gigs;
    private FileManager _fileManager;

    public Menu()
    {
        _library = new SongLibrary();
        _gigs = new List<Gig>();
        _fileManager = new FileManager("songs.txt");
    }

    public void Run()
    {
        string choice = "";
        while (choice != "5")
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
                BuildSetlist();
            }
            else if (choice == "3")
            {
                CreateGig();
            }
            else if (choice == "4")
            {
                Console.WriteLine("Saving is not finished yet.");
            }
            else if (choice != "5")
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
        Console.WriteLine("  2. Build a setlist");
        Console.WriteLine("  3. Create a gig");
        Console.WriteLine("  4. Save");
        Console.WriteLine("  5. Quit");
    }

    private void AddSongToLibrary()
    {
        Console.Write("Is it an (1) original or (2) cover? ");
        string type = Console.ReadLine();

        Console.Write("Title: ");
        string title = Console.ReadLine();
        Console.Write("Key: ");
        string key = Console.ReadLine();
        Console.Write("Tempo (BPM): ");
        int tempo = int.Parse(Console.ReadLine());
        Console.Write("Length in seconds: ");
        int duration = int.Parse(Console.ReadLine());

        Song song;
        if (type == "1")
        {
            Console.Write("Writer: ");
            string writer = Console.ReadLine();
            Console.Write("Year written: ");
            int year = int.Parse(Console.ReadLine());
            song = new OriginalSong(title, key, tempo, duration, writer, year);
        }
        else
        {
            Console.Write("Original artist: ");
            string artist = Console.ReadLine();
            song = new CoverSong(title, key, tempo, duration, artist);
        }

        Console.WriteLine($"Created: {song.GetDisplayText()}");
    }

    private void BuildSetlist()
    {
        Setlist setlist = new Setlist("Test Set");
        setlist.AddSong(new OriginalSong("Late Train Home", "G", 120, 215, "Max Hancock", 2025));
        setlist.AddSong(new CoverSong("Dreams", "F", 120, 257, "Fleetwood Mac"));
        setlist.AddSong(new OriginalSong("Porch Light", "D", 92, 188, "Max Hancock", 2026));
        setlist.Display();
    }

    private void CreateGig()
    {
        Console.WriteLine("Creating gigs is not finished yet.");
    }
}
