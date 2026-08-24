using FluentAssertions;
using MMP.Application.Abstractions.Persistence;
using MMP.Application.Abstractions.Security;
using MMP.Application.Auth;
using MMP.Application.Auth.Handlers;
using MMP.Application.Common.Exceptions;
using MMP.Domain.Entities;
using NSubstitute;

namespace MMP.Application.Tests.Auth;

public class LoginUserHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenGenerator _tokens = Substitute.For<ITokenGenerator>();
    private readonly LoginUserHandler _handler;

    private readonly User _existing = new("alex@gmail.com", "Alex", "stored-hash");

    public LoginUserHandlerTests()
    {
        _tokens.Generate(Arg.Any<User>())
               .Returns(new AccessToken("jwt-token", DateTime.UtcNow.AddHours(1)));
        _handler = new LoginUserHandler(_users, _hasher, _tokens);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        _users.GetByEmailAsync("alex@gmail.com").Returns(_existing);
        _hasher.Verify("sup3rs3cret", "stored-hash").Returns(true);

        var result = await _handler.Handle(new LoginUserCommand("alex@gmail.com", "P@ssW0rd"));

        result.Token.Should().Be("jwt-token");
        result.UserId.Should().Be(_existing.Id);
    }

    [Fact]
    public async Task Login_NormalizesEmailBeforeLookup()
    {
        _users.GetByEmailAsync("alex@gmail.com").Returns(_existing);
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(true);

        await _handler.Handle(new LoginUserCommand("  ALEX@gmail.COM ", "P@ssW0rd"));

        await _users.Received(1).GetByEmailAsync("alex@gmail.com", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Login_WithUnknownEmail_ThrowsInvalidCredentials()
    {
        _users.GetByEmailAsync(Arg.Any<string>()).Returns((User?)null);

        var act = () => _handler.Handle(new LoginUserCommand("ghost@gmail.com", "blablabla"));

        await act.Should().ThrowAsync<InvalidCredentialsException>();
    }

    [Fact]
    public async Task Login_WithWrongPassword_ThrowsInvalidCredentialsAndIssuesNoToken()
    {
        _users.GetByEmailAsync("alex@gmail.com").Returns(_existing);
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(false);

        var act = () => _handler.Handle(new LoginUserCommand("alex@gmail.com", "wrongpass1"));

        await act.Should().ThrowAsync<InvalidCredentialsException>();
        _tokens.DidNotReceive().Generate(Arg.Any<User>());
    }
}