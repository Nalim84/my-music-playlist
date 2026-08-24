using MMP.Application.Abstractions.Messaging;
using MMP.Application.Abstractions.Persistence;

namespace MMP.Application.Playlists.Handlers;

public sealed class GetPlaylistByIdHandler(IPlaylistRepository playlists, ITrackRepository tracks)
    : IQueryHandler<GetPlaylistByIdQuery, PlaylistDetailDto>
{
    public async Task<PlaylistDetailDto> Handle(GetPlaylistByIdQuery query, CancellationToken ct = default)
    {
        var playlist = PlaylistAccess.EnsureOwnedBy(await playlists.GetByIdAsync(query.PlaylistId, ct), query.PlaylistId, query.RequesterId);

        var trackIds = playlist.Items.Select(i => i.TrackId).ToList();
        var trackById = (await tracks.GetByIdsAsync(trackIds, ct)).ToDictionary(t => t.Id);

        return playlist.ToDetail(trackById);
    }
}
