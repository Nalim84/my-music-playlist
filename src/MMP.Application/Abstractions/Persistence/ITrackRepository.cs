using MMP.Domain.Entities;

namespace MMP.Application.Abstractions.Persistence;

public interface ITrackRepository
{
    Task<Track?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Track>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
    Task<IReadOnlyList<Track>> SearchAsync(string? term, int page, int pageSize, CancellationToken ct = default);
    Task<int> CountAsync(string? term, CancellationToken ct = default);
    Task<IReadOnlyList<Track>> ListAllAsync(CancellationToken ct = default);
}