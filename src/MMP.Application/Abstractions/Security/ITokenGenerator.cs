using MMP.Domain.Entities;

namespace MMP.Application.Abstractions.Security;

public interface ITokenGenerator
{
    AccessToken Generate(User user);
}

public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);