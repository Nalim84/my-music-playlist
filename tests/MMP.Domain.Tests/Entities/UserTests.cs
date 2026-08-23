using FluentAssertions;
using MMP.Domain.Entities;
using MMP.Domain.Exceptions;

namespace MMP.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void User_Should_Be_Created_With_Valid_Data()
    {
        var user = new User("alex@gmail.com", "Alex", "hashed-password");

        user.Id.Should().NotBeEmpty();
        user.Email.Should().Be("alex@gmail.com");
        user.DisplayName.Should().Be("Alex");
        user.PasswordHash.Should().Be("hashed-password");
    }

    [Fact]
    public void User_NormalizesEmailToLowercaseAndTrims()
    {
        var user = new User("  ALEX@gmail.COM  ", "Alex", "hash");

        user.Email.Should().Be("alex@gmail.com");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    [InlineData("missing@domain")]
    [InlineData("@nolocalpart.com")]
    public void User_WithInvalidEmail_ThrowsInvalidUser(string email)
    {
        var act = () => new User(email, "Alex", "hash");

        act.Should().Throw<InvalidUserException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void User_WithBlankDisplayName_ThrowsInvalidUser(string displayName)
    {
        var act = () => new User("alex@gmail.com", displayName, "hash");

        act.Should().Throw<InvalidUserException>();
    }

    [Fact]
    public void User_WithBlankPasswordHash_ThrowsInvalidUser()
    {
        var act = () => new User("alex@gmail.com", "Alex", "  ");

        act.Should().Throw<InvalidUserException>();
    }
}
