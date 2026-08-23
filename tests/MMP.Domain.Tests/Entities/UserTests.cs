using FluentAssertions;

namespace MMP.Domain.Tests.Entities;

pu class UserTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesUser()
    {
        var user = new User("alex@gmail.com", "Alex", "hashed-password");

        user.Id.Should().NotBeEmpty();
        user.Email.Should().Be("alex@gmail.com");
        user.DisplayName.Should().Be("Alex");
        user.PasswordHash.Should().Be("hashed-password");
    }

    [Fact]
    public void Constructor_NormalizesEmailToLowercaseAndTrims()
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
    public void Constructor_WithInvalidEmail_ThrowsInvalidUser(string email)
    {
        var act = () => new User(email, "Alex", "hash");

        act.Should().Throw<InvalidUserException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithBlankDisplayName_ThrowsInvalidUser(string displayName)
    {
        var act = () => new User("alex@gmail.com", displayName, "hash");

        act.Should().Throw<InvalidUserException>();
    }

    [Fact]
    public void Constructor_WithBlankPasswordHash_ThrowsInvalidUser()
    {
        var act = () => new User("alex@gmail.com", "Alex", "  ");

        act.Should().Throw<InvalidUserException>();
    }
}
