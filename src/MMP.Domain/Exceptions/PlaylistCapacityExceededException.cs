namespace MMP.Domain.Exceptions;

public sealed class PlaylistCapacityExceededException(Guid playlistId, int maxTracks)
    : DomainException($"Playlist {playlistId} has reached its limit of {maxTracks} tracks.")
{
    public Guid PlaylistId { get; } = playlistId;
    public int MaxTracks { get; } = maxTracks;
}
