using Microsoft.Extensions.DependencyInjection;
using MMP.Application.Abstractions.Messaging;
using MMP.Application.Auth;
using MMP.Application.Auth.Handlers;
using MMP.Application.Common;
using MMP.Application.Playlists;
using MMP.Application.Playlists.Handlers;
using MMP.Application.Tracks;
using MMP.Application.Tracks.Handlers;
using MMP.Application.Tracks.Operations;

namespace MMP.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<RegisterUserCommand, AuthResult>, RegisterUserHandler>();
        services.AddScoped<ICommandHandler<LoginUserCommand, AuthResult>, LoginUserHandler>();

        services.AddScoped<ICommandHandler<CreatePlaylistCommand, PlaylistSummaryDto>, CreatePlaylistHandler>();
        services.AddScoped<ICommandHandler<UpdatePlaylistCommand, PlaylistSummaryDto>, UpdatePlaylistHandler>();
        services.AddScoped<ICommandHandler<DeletePlaylistCommand>, DeletePlaylistHandler>();
        services.AddScoped<ICommandHandler<AddTrackToPlaylistCommand>, AddTrackToPlaylistHandler>();
        services.AddScoped<ICommandHandler<RemoveTrackFromPlaylistCommand>, RemoveTrackFromPlaylistHandler>();

        services.AddScoped<IQueryHandler<GetPlaylistByIdQuery, PlaylistDetailDto>, GetPlaylistByIdHandler>();
        services.AddScoped<IQueryHandler<ListPlaylistsQuery, IReadOnlyList<PlaylistSummaryDto>>, ListPlaylistsHandler>();

        services.AddScoped<IQueryHandler<SearchTracksQuery, PagedResult<TrackDto>>, SearchTracksHandler>();
        services.AddScoped<IQueryHandler<GetRecommendationsQuery, IReadOnlyList<RecommendationDto>>, GetRecommendationsHandler>();

        return services;
    }
}
