namespace MMP.Application.Playlists
{
    public sealed record GetPlaylistByIdQuery(Guid PlaylistId, Guid RequesterId);
    public sealed record ListPlaylistsQuery(Guid OwnerId);
}
