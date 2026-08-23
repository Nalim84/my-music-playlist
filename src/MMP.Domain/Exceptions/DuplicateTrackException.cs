namespace MMP.Domain.Exceptions;

public sealed class DuplicateTrackException(Guid playlistId, Guid trackId)
    : DomainException($"Track {trackId} is already in playlist {playlistId}.")
{
    public Guid PlaylistId { get; } = playlistId;
    public Guid TrackId { get; } = trackId;
}
