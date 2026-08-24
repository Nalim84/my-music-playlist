using MMP.Application.Abstractions.Persistence;
using MMP.Domain.Entities;

namespace MMP.Application.Playlists.Handlers;

public sealed class CreatePlaylistHandler(IPlaylistRepository playlists, IUnitOfWork unitOfWork)
{
    public async Task<PlaylistSummaryDto> Handle(CreatePlaylistCommand command, CancellationToken ct = default)
    {
        var playlist = new Playlist(command.OwnerId, command.Name, command.Description);

        await playlists.AddAsync(playlist, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return playlist.ToSummary();
    }
}
