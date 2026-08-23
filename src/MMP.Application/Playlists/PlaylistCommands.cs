namespace MMP.Application.Playlists;

public sealed record CreatePlaylistCommand(Guid OwnerId, string Name, string? Description);
public sealed record UpdatePlaylistCommand(Guid PlaylistId, Guid RequesterId, string Name, string? Description);
public sealed record DeletePlaylistCommand(Guid PlaylistId, Guid RequesterId);
public sealed record AddTrackToPlaylistCommand(Guid PlaylistId, Guid RequesterId, Guid TrackId);
public sealed record RemoveTrackFromPlaylistCommand(Guid PlaylistId, Guid RequesterId, Guid TrackId);

public sealed record GetPlaylistByIdQuery(Guid PlaylistId, Guid RequesterId);
public sealed record ListPlaylistsQuery(Guid OwnerId);
