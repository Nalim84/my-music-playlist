using Microsoft.EntityFrameworkCore;
using MMP.Application.Abstractions.Persistence;
using MMP.Domain.Entities;
using MMP.Infrastructure.Persistence.Configurations;

namespace MMP.Infrastructure.Persistence.Repositories;

public sealed class PlaylistRepository(AppDbContext db) : IPlaylistRepository
{
    public Task<Playlist?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Playlists
          .Include(PlaylistConfiguration.ItemsField)
          .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Playlist>> ListByOwnerAsync(Guid ownerId, CancellationToken ct = default) =>
        await db.Playlists
                .Include(PlaylistConfiguration.ItemsField)
                .Where(p => p.OwnerId == ownerId)
                .OrderByDescending(p => p.UpdatedAtUtc)
                .ToListAsync(ct);

    public async Task AddAsync(Playlist playlist, CancellationToken ct = default) =>
        await db.Playlists.AddAsync(playlist, ct);

    public void Remove(Playlist playlist) => db.Playlists.Remove(playlist);
}
