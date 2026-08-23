namespace MMP.Domain.Exceptions;

public sealed class TrackNotInPlaylistException(Guid playlistId, Guid trackId)
    : DomainException($"Track {trackId} is not in playlist {playlistId}.")
{
    public Guid PlaylistId { get; } = playlistId;
    public Guid TrackId { get; } = trackId;
}