namespace MMP.Application.Playlists;

public sealed record PlaylistSummaryDto(
    Guid Id,
    string Name,
    string? Description,
    int TrackCount,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public sealed record PlaylistTrackDto(
    Guid TrackId,
    int Position,
    string Title,
    string Artist,
    string Genre,
    string? Album,
    int DurationSeconds,
    int ReleaseYear);

public sealed record PlaylistDetailDto(
    Guid Id,
    string Name,
    string? Description,
    int TotalDurationSeconds,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    IReadOnlyList<PlaylistTrackDto> Tracks);
