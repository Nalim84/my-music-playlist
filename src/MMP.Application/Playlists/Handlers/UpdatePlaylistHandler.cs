using MMP.Application.Abstractions.Messaging;
using MMP.Application.Abstractions.Persistence;

namespace MMP.Application.Playlists.Handlers;

public sealed class UpdatePlaylistHandler(IPlaylistRepository playlists, IUnitOfWork unitOfWork)
     : ICommandHandler<UpdatePlaylistCommand, PlaylistSummaryDto>
{
    public async Task<PlaylistSummaryDto> Handle(UpdatePlaylistCommand command, CancellationToken ct = default)
    {
        var playlist = PlaylistAccess.EnsureOwnedBy(
            await playlists.GetByIdAsync(command.PlaylistId, ct), command.PlaylistId, command.RequesterId);

        playlist.Rename(command.Name);
        playlist.ChangeDescription(command.Description);

        await unitOfWork.SaveChangesAsync(ct);

        return playlist.ToSummary();
    }
}
