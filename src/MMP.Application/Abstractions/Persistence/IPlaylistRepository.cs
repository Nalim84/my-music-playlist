using MMP.Domain.Entities;

namespace MMP.Application.Abstractions.Persistence;

public interface IPlaylistRepository
{
    Task<Playlist?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Playlist>> ListByOwnerAsync(Guid ownerId, CancellationToken ct = default);
    Task AddAsync(Playlist playlist, CancellationToken ct = default);
    void Remove(Playlist playlist);
}
