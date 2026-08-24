using Microsoft.EntityFrameworkCore;
using MMP.Application.Abstractions.Security;
using MMP.Domain.Entities;


namespace MMP.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public const string DemoEmail = "alex@gmail.com";
    public const string DemoPassword = "P@ssw0rd";
    public const string DemoDisplayName = "Alex Nalim";

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher passwordHasher, CancellationToken ct = default)
    {
        if (!await db.Tracks.AnyAsync(ct))
        {
            db.Tracks.AddRange(BuildCatalog());
            await db.SaveChangesAsync(ct);
        }

        var demoUser = await db.Users.FirstOrDefaultAsync(u => u.Email == DemoEmail, ct);
        if (demoUser is null)
        {
            demoUser = new User(DemoEmail, DemoDisplayName, passwordHasher.Hash(DemoPassword));
            db.Users.Add(demoUser);
            await db.SaveChangesAsync(ct);
        }

        var hasPlaylist = await db.Playlists.AnyAsync(p => p.OwnerId == demoUser.Id, ct);
        if (hasPlaylist) return;

        var bossaNova = await db.Tracks
            .Where(t => t.Genre == "Bossa Nova")
            .OrderBy(t => t.ReleaseYear)
            .Take(3)
            .ToListAsync(ct);

        var playlist = new Playlist(demoUser.Id, "Bossa Essentials", "Classicos para comecar");
        foreach (var track in bossaNova)
            playlist.AddTrack(track.Id);

        db.Playlists.Add(playlist);
        await db.SaveChangesAsync(ct);
    }

    private static IEnumerable<Track> BuildCatalog() =>
    [
  
    new("Stairway to Heaven",    "Led Zeppelin",      "Rock",       482, 1971, "Led Zeppelin IV"),
    new("Bohemian Rhapsody",     "Queen",             "Rock",       355, 1975, "A Night at the Opera"),
    new("Comfortably Numb",      "Pink Floyd",        "Rock",       382, 1979, "The Wall"),
    new("Smells Like Teen Spirit", "Nirvana",         "Rock",       301, 1991, "Nevermind"),
    new("Enter Sandman",         "Metallica",         "Rock",       331, 1991, "Metallica"),

    new("Take Five",             "Dave Brubeck",      "Jazz",       324, 1959, "Time Out"),
    new("So What",               "Miles Davis",       "Jazz",       545, 1959, "Kind of Blue"),
    new("My Favorite Things",    "John Coltrane",     "Jazz",       819, 1961, "My Favorite Things"),
    new("Blue in Green",         "Miles Davis",       "Jazz",       327, 1959, "Kind of Blue"),

    new("Billie Jean",           "Michael Jackson",   "Pop",        294, 1982, "Thriller"),
    new("Like a Prayer",         "Madonna",           "Pop",        341, 1989, "Like a Prayer"),
    new("Rolling in the Deep",   "Adele",             "Pop",        228, 2010, "21"),

    new("Blue Monday",           "New Order",         "Electronic", 448, 1983, "Power, Corruption & Lies"),
    new("Around the World",      "Daft Punk",         "Electronic", 428, 1997, "Homework")
    ];
}
