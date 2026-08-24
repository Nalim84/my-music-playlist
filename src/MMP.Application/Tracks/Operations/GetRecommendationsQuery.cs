namespace MMP.Application.Tracks.Operations;

public sealed record GetRecommendationsQuery(Guid PlaylistId, Guid RequesterId, int Limit);