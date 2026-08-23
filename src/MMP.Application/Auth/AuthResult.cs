namespace MMP.Application.Auth;

public sealed record AuthResult(string Token,DateTime ExpiresAtUtc,
    Guid UserId,string Email, string DisplayName);