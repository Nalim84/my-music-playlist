using FluentAssertions;
using MMP.Domain.Entities;
using MMP.Domain.Exceptions;

namespace MMP.Domain.Tests.Entities;

public class TrackTests
{
    private static Track NewTrack() => new("Stairway to Heaven", "Led Zeppelin", "Rock", 488, 1971);

    [Fact]
    public void Track_Should_Be_Created_With_Valid_Data()
    {
        var track = new Track("Stairway to Heaven", "Led Zeppelin", "Rock", 488, 1971, "Led Zeppelin IV");

        track.Id.Should().NotBeEmpty();
        track.Title.Should().Be("Stairway to Heaven");
        track.Artist.Should().Be("Led Zeppelin");
        track.Genre.Should().Be("Rock");
        track.DurationSeconds.Should().Be(488);
        track.ReleaseYear.Should().Be(1971);
        track.Album.Should().Be("Led Zeppelin IV");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Track_WithBlankTitle_ThrowsInvalidTrack(string title)
    {
        var act = () => new Track(title, "Led Zeppelin", "Rock", 488, 1971);

        act.Should().Throw<InvalidTrackException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Track_WithBlankArtist_ThrowsInvalidTrack(string artist)
    {
        var act = () => new Track("Stairway to Heaven", artist, "Rock", 488, 1971);

        act.Should().Throw<InvalidTrackException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Track_WithNonPositiveDuration_ThrowsInvalidTrack(int duration)
    {
        var act = () => new Track("Stairway to Heaven", "Led Zeppelin", "Rock", duration, 1971);

        act.Should().Throw<InvalidTrackException>();
    }

    [Fact]
    public void Track_TrimsTextFields()
    {
        var track = new Track("  Stairway to Heaven  ", "  Led Zeppelin  ", "  Rock  ", 488, 1971);

        track.Title.Should().Be("Stairway to Heaven");
        track.Artist.Should().Be("Led Zeppelin");
        track.Genre.Should().Be("Rock");
    }
}
