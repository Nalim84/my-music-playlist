using MMP.Application.Abstractions.Messaging;
using MMP.Application.Abstractions.Persistence;
using MMP.Application.Common.Exceptions;

namespace MMP.Application.Playlists.Handlers;

public sealed class AddTrackToPlaylistHandler(
    IPlaylistRepository playlists,
    ITrackRepository tracks,
    IUnitOfWork unitOfWork) : ICommandHandler<AddTrackToPlaylistCommand>
{
    public async Task Handle(AddTrackToPlaylistCommand command, CancellationToken ct = default)
    {
        var playlist = PlaylistAccess
                            .EnsureOwnedBy(await playlists.GetByIdAsync(command.PlaylistId, ct), 
                                command.PlaylistId, command.RequesterId);

        if (!await tracks.ExistsAsync(command.TrackId, ct))
            throw new NotFoundException("Track", command.TrackId);

        playlist.AddTrack(command.TrackId);

        await unitOfWork.SaveChangesAsync(ct);
    }
}
