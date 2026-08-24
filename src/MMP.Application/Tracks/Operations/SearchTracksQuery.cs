namespace MMP.Application.Tracks.Operations;

public sealed record SearchTracksQuery(string? Term, int Page, int PageSize);