using MMP.Application.Abstractions.Security;
using Microsoft.AspNetCore.Identity;

namespace MMP.Infrastructure.Security;

public sealed class IdentityPasswordHasher : IPasswordHasher
{
    private static readonly object HashOwner = new();
    private readonly PasswordHasher<object> _inner = new();

    public string Hash(string password) => _inner.HashPassword(HashOwner, password);

    public bool Verify(string password, string hash) =>
        _inner.VerifyHashedPassword(HashOwner, hash, password)
            is PasswordVerificationResult.Success
            or PasswordVerificationResult.SuccessRehashNeeded;
}
