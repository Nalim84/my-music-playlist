using MMP.Domain.Exceptions;

namespace MMP.Domain.Entities;

public class Track
{
    public const int MinReleaseYear = 1877;

    private Track() { }

    public Track(string title, string artist, string genre, int durationSeconds, int releaseYear, string? album = null)
    {
        Id = Guid.NewGuid();
        Title = Require(title, nameof(title));
        Artist = Require(artist, nameof(artist));
        Genre = Require(genre, nameof(genre));
        Album = album?.Trim();

        if (durationSeconds <= 0)
            throw new InvalidTrackException("Track duration must be greater than zero.");

        if (releaseYear < MinReleaseYear)
            throw new InvalidTrackException($"Release year must be {MinReleaseYear} or later.");

        DurationSeconds = durationSeconds;
        ReleaseYear = releaseYear;
    }

    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string Artist { get; private set; } = null!;
    public string Genre { get; private set; } = null!;
    public string? Album { get; private set; }
    public int DurationSeconds { get; private set; }
    public int ReleaseYear { get; private set; }

    public TimeSpan Duration => TimeSpan.FromSeconds(DurationSeconds);

    private static string Require(string value, string field) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new InvalidTrackException($"Track {field} is required.")
            : value.Trim();
}

