using MMP.Application.Abstractions.Messaging;
using MMP.Application.Abstractions.Persistence;
using MMP.Application.Common;
using MMP.Application.Tracks.Operations;

namespace MMP.Application.Tracks.Handlers;

public sealed class SearchTracksHandler(ITrackRepository tracks)
     : IQueryHandler<SearchTracksQuery, PagedResult<TrackDto>>
{
    public const int MaxPageSize = 100;
    public const int DefaultPageSize = 20;

    public async Task<PagedResult<TrackDto>> Handle(SearchTracksQuery query, CancellationToken ct = default)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = query.PageSize <= 0
            ? DefaultPageSize
            : Math.Min(query.PageSize, MaxPageSize);

        var items = await tracks.SearchAsync(query.Term, page, pageSize, ct);
        var total = await tracks.CountAsync(query.Term, ct);

        return new PagedResult<TrackDto>(items.Select(t => t.ToDto()).ToList(), page, pageSize, total);
    }
}
