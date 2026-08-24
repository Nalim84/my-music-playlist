namespace MMP.Application.Auth;

public sealed record RegisterUserCommand(string Email, string DisplayName, string Password);