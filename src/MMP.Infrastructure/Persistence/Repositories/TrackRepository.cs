using Microsoft.EntityFrameworkCore;
using MMP.Application.Abstractions.Persistence;
using MMP.Domain.Entities;

namespace MMP.Infrastructure.Persistence.Repositories
{
    public sealed class TrackRepository(AppDbContext db) : ITrackRepository
    {
        private IQueryable<Track> Query => db.Tracks.AsNoTracking();

        public Task<Track?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            Query.FirstOrDefaultAsync(t => t.Id == id, ct);

        public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
            Query.AnyAsync(t => t.Id == id, ct);

        public async Task<IReadOnlyList<Track>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        {
            var wanted = ids.ToArray();
            return wanted.Length == 0
                ? []
                : await Query.Where(t => wanted.Contains(t.Id)).ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Track>> SearchAsync(
            string? term, int page, int pageSize, CancellationToken ct = default) =>
            await Filter(Query, term)
                  .OrderBy(t => t.Artist).ThenBy(t => t.Title)
                  .Skip((page - 1) * pageSize)
                  .Take(pageSize)
                  .ToListAsync(ct);

        public Task<int> CountAsync(string? term, CancellationToken ct = default) =>
            Filter(Query, term).CountAsync(ct);

        public async Task<IReadOnlyList<Track>> ListAllAsync(CancellationToken ct = default) =>
            await Query.ToListAsync(ct);

        private static IQueryable<Track> Filter(IQueryable<Track> query, string? term) =>
            string.IsNullOrWhiteSpace(term)
                ? query
                : query.Where(t => EF.Functions.Like(t.Title, $"%{term}%")
                                || EF.Functions.Like(t.Artist, $"%{term}%")
                                || EF.Functions.Like(t.Genre, $"%{term}%"));
    }
}
