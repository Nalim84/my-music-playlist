using MMP.Application.Abstractions.Messaging;
using MMP.Application.Abstractions.Persistence;

namespace MMP.Application.Playlists.Handlers;

public sealed class RemoveTrackFromPlaylistHandler(IPlaylistRepository playlists, IUnitOfWork unitOfWork)
    : ICommandHandler<RemoveTrackFromPlaylistCommand>
{
    public async Task Handle(RemoveTrackFromPlaylistCommand command, CancellationToken ct = default)
    {
        var playlist = PlaylistAccess.EnsureOwnedBy(
            await playlists.GetByIdAsync(command.PlaylistId, ct), command.PlaylistId, command.RequesterId);

        playlist.RemoveTrack(command.TrackId);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
