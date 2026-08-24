using MMP.Domain.Entities;

namespace MMP.Application.Tracks;

internal static class TrackMapper
{
    public static TrackDto ToDto(this Track track) =>
        new(track.Id, track.Title, track.Artist, track.Genre,
            track.Album, track.DurationSeconds, track.ReleaseYear);
}