# Setlist Manager

A C# console app for musicians to keep a library of songs, plan gigs, and build the setlist for each gig. Final project for CSE 210.

## What it does
1. **Add a song**: an original (writer and year), a cover (original artist), or a medley (a list of songs played together).
2. **View the song library**: every song, with its key, tempo and length.
3. **Create a gig**: the date, the venue (name, city, capacity) and a setlist name.
4. **Build a setlist for a gig**: add songs from the library, remove them, or move them to a new position. The total set time updates as you go.
5. **View gigs**: a summary of each gig with its full setlist.
6. **Save**: writes `setlist_data_songs.txt` and `setlist_data_gigs.txt`. The program loads these files when it starts.


