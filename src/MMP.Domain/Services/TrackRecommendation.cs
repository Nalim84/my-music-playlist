using MMP.Domain.Entities;

namespace MMP.Domain.Services;

public sealed record TrackRecommendation(Track Track, int Score, IReadOnlyList<string> Reasons);