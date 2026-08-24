namespace MMP.Application.Tracks;

public sealed record TrackDto(Guid Id, string Title, string Artist,
            string Genre, string? Album, int DurationSeconds, int ReleaseYear);

public sealed record RecommendationDto(TrackDto Track, int Score, IReadOnlyList<string> Reasons);