using MMP.Application.Abstractions.Persistence;

namespace MMP.Application.Playlists.Handlers;

public sealed class ListPlaylistsHandler(IPlaylistRepository playlists)
{
    public async Task<IReadOnlyList<PlaylistSummaryDto>> Handle(ListPlaylistsQuery query, CancellationToken ct = default)
    {
        var owned = await playlists.ListByOwnerAsync(query.OwnerId, ct);
        return owned.Select(p => p.ToSummary()).ToList();
    }
}
