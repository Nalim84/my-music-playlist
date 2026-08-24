using MMP.Application.Abstractions.Messaging;
using MMP.Application.Abstractions.Persistence;
using MMP.Application.Abstractions.Security;
using MMP.Application.Common.Exceptions;
using MMP.Domain.Entities;

namespace MMP.Application.Auth.Handlers;

public sealed class RegisterUserHandler(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator) : ICommandHandler<RegisterUserCommand, AuthResult>
{
    public const int MinPasswordLength = 8;

    public async Task<AuthResult> Handle(RegisterUserCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < MinPasswordLength)
            throw new ValidationException($"Password must be at least {MinPasswordLength} characters long.");

        var email = Normalize(command.Email);

        if (await users.EmailExistsAsync(email, ct))
            throw new EmailAlreadyInUseException(email);

      
        var user = new User(email, command.DisplayName, passwordHasher.Hash(command.Password));

        await users.AddAsync(user, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var token = tokenGenerator.Generate(user);
        return new AuthResult(token.Value, token.ExpiresAtUtc, user.Id, user.Email, user.DisplayName);
    }

    internal static string Normalize(string? email) => email?.Trim().ToLowerInvariant() ?? string.Empty;
}