using Microsoft.EntityFrameworkCore;
using MMP.Application.Abstractions.Persistence;
using MMP.Domain.Entities;


namespace MMP.Infrastructure.Persistence.Repositories
{
    public sealed class UserRepository(AppDbContext db) : IUserRepository
    {
        public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

        public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
            db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

        public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) =>
            db.Users.AnyAsync(u => u.Email == email, ct);

        public async Task AddAsync(User user, CancellationToken ct = default) =>
            await db.Users.AddAsync(user, ct);
    }
}
