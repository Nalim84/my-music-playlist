using MMP.Domain.Entities;

namespace MMP.Application.Playlists;

internal static class PlaylistMapper
{
    public static PlaylistSummaryDto ToSummary(this Playlist playlist) =>
        new(playlist.Id,
            playlist.Name,
            playlist.Description,
            playlist.Items.Count,
            playlist.CreatedAtUtc,
            playlist.UpdatedAtUtc);

    public static PlaylistDetailDto ToDetail(this Playlist playlist, IReadOnlyDictionary<Guid, Track> trackById)
    {
        var tracks = playlist.Items
            .Where(item => trackById.ContainsKey(item.TrackId))
            .Select(item =>
            {
                var track = trackById[item.TrackId];
                return new PlaylistTrackDto(
                    track.Id, item.Position, track.Title, track.Artist,
                    track.Genre, track.Album, track.DurationSeconds, track.ReleaseYear);
            })
            .ToList();

        return new PlaylistDetailDto(
            playlist.Id,
            playlist.Name,
            playlist.Description,
            tracks.Sum(t => t.DurationSeconds),
            playlist.CreatedAtUtc,
            playlist.UpdatedAtUtc,
            tracks);
    }
}
