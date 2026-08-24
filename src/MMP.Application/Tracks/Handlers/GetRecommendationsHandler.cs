using MMP.Application.Abstractions.Messaging;
using MMP.Application.Abstractions.Persistence;
using MMP.Application.Playlists;
using MMP.Application.Tracks.Operations;
using MMP.Domain.Services;

namespace MMP.Application.Tracks.Handlers;

public sealed class GetRecommendationsHandler(IPlaylistRepository playlists, ITrackRepository tracks)
    : IQueryHandler<GetRecommendationsQuery, IReadOnlyList<RecommendationDto>>
{
    public async Task<IReadOnlyList<RecommendationDto>> Handle(
        GetRecommendationsQuery query, CancellationToken ct = default)
    {
        var playlist = PlaylistAccess.EnsureOwnedBy(
            await playlists.GetByIdAsync(query.PlaylistId, ct), query.PlaylistId, query.RequesterId);

        var playlistTracks = await tracks.GetByIdsAsync(
            playlist.Items.Select(i => i.TrackId), ct);

        if (playlistTracks.Count == 0)
            return [];

        var catalog = await tracks.ListAllAsync(ct);

        return TrackRecommender
            .Recommend(playlistTracks, catalog, query.Limit)
            .Select(r => new RecommendationDto(r.Track.ToDto(), r.Score, r.Reasons))
            .ToList();
    }
}
