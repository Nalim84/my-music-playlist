using MMP.Application.Abstractions.Messaging;
using MMP.Application.Abstractions.Persistence;

namespace MMP.Application.Playlists.Handlers;

public sealed class DeletePlaylistHandler(IPlaylistRepository playlists, IUnitOfWork unitOfWork)
    : ICommandHandler<DeletePlaylistCommand>
{
    public async Task Handle(DeletePlaylistCommand command, CancellationToken ct = default)
    {
        var playlist = PlaylistAccess.EnsureOwnedBy(
            await playlists.GetByIdAsync(command.PlaylistId, ct), command.PlaylistId, command.RequesterId);

        playlists.Remove(playlist);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
