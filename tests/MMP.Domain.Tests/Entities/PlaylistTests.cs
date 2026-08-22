using FluentAssertions;

namespace MMP.Domain.Tests.Entities;

public class PlaylistTests
{
    [Fact]
    public void Playlist_Should_Be_Created_With_Owner_And_No_Tracks()
    {
        var ownerId = Guid.NewGuid();

        var playlist = new Playlist(ownerId, "Rock");

        playlist.OwnerId.Should().Be(ownerId);
        playlist.Name.Should().Be("Rock");
        playlist.Items.Should().BeEmpty();
    }
}
