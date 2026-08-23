using MMP.Application.Common.Exceptions;
using MMP.Domain.Entities;

namespace MMP.Application.Playlists;

internal class PlaylistAccess
{
    public static Playlist EnsureOwnedBy(Playlist? playlist, Guid playlistId, Guid requesterId) =>
            playlist is null || playlist.OwnerId != requesterId ? 
                throw new NotFoundException("Playlist", playlistId) : playlist;
}
