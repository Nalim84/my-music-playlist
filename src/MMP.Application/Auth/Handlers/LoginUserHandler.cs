using MMP.Application.Abstractions.Messaging;
using MMP.Application.Abstractions.Persistence;
using MMP.Application.Abstractions.Security;
using MMP.Application.Common.Exceptions;

namespace MMP.Application.Auth.Handlers;

public sealed class LoginUserHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator) : ICommandHandler<LoginUserCommand, AuthResult>
{
    public async Task<AuthResult> Handle(LoginUserCommand command, CancellationToken ct = default)
    {
        var email = RegisterUserHandler.Normalize(command.Email);
        var user = await users.GetByEmailAsync(email, ct);

        if (user is null || !passwordHasher.Verify(command.Password, user.PasswordHash))
            throw new InvalidCredentialsException();

        var token = tokenGenerator.Generate(user);
        return new AuthResult(token.Value, token.ExpiresAtUtc, user.Id, user.Email, user.DisplayName);
    }
}