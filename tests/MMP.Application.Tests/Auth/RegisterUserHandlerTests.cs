using FluentAssertions;
using MMP.Application.Abstractions.Persistence;
using MMP.Application.Abstractions.Security;
using MMP.Application.Common.Exceptions;
using MMP.Domain.Entities;
using NSubstitute;

namespace MMP.Application.Tests.Auth;

public class RegisterUserHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenGenerator _tokens = Substitute.For<ITokenGenerator>();
    private readonly RegisterUserHandler _handler;

    public RegisterUserHandlerTests()
    {
        _hasher.Hash(Arg.Any<string>()).Returns(call => $"hashed::{call.Arg<string>()}");
        _tokens.Generate(Arg.Any<User>())
               .Returns(new AccessToken("jwt-token", DateTime.UtcNow.AddHours(1)));
        _handler = new RegisterUserHandler(_users, _unitOfWork, _hasher, _tokens);
    }

    private static RegisterUserCommand ValidCommand =>
        new("alex@gmail.com", "Alex", "P@ssW0rd");

    [Fact]
    public async Task Login_WithNewEmail_PersistsUserAndReturnsToken()
    {
        _users.EmailExistsAsync("alex@gmail.com").Returns(false);

        var result = await _handler.Handle(ValidCommand);

        result.Token.Should().Be("jwt-token");
        result.Email.Should().Be("alex@gmail.com");
        result.DisplayName.Should().Be("Alex");
        await _users.Received(1).AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Login_NeverPersistsThePlainTextPassword()
    {
        _users.EmailExistsAsync(Arg.Any<string>()).Returns(false);
        User? persisted = null;
        await _users.AddAsync(Arg.Do<User>(u => persisted = u), Arg.Any<CancellationToken>());

        await _handler.Handle(ValidCommand);

        persisted!.PasswordHash.Should().Be("hashed::P@ssW0rd");
        persisted.PasswordHash.Should().NotContain("P@ssW0rd".AsSpan().ToString().Replace("hashed::", ""));
        _hasher.Received(1).Hash("P@ssW0rd");
    }

    [Fact]
    public async Task Login_WithEmailAlreadyRegistered_ThrowsAndDoesNotPersist()
    {
        _users.EmailExistsAsync("alex@gmail.com").Returns(true);

        var act = () => _handler.Handle(ValidCommand);

        await act.Should().ThrowAsync<EmailAlreadyInUseException>();
        await _users.DidNotReceive().AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("short")]
    [InlineData("")]
    public async Task Login_WithPasswordBelowMinimumLength_ThrowsValidation(string password)
    {
        _users.EmailExistsAsync(Arg.Any<string>()).Returns(false);

        var act = () => _handler.Handle(ValidCommand with { Password = password });

        await act.Should().ThrowAsync<ValidationException>();
    }
}

