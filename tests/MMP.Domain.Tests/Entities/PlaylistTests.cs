using FluentAssertions;
using MMP.Domain.Entities;
using MMP.Domain.Exceptions;

namespace MMP.Domain.Tests.Entities;

public class PlaylistTests
{
    private static Playlist NewPlaylist() => new(Guid.NewGuid(), "Rock");

    [Fact]
    public void Playlist_Should_Be_Created_With_Owner_And_No_Tracks()
    {
        var ownerId = Guid.NewGuid();

        var playlist = new Playlist(ownerId, "Rock");

        playlist.OwnerId.Should().Be(ownerId);
        playlist.Name.Should().Be("Rock");
        playlist.Items.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Playlist__WithBlankName_ThrowsInvalidPlaylistName(string? name)
    {
        var act = () => new Playlist(Guid.NewGuid(), name!);

        act.Should().Throw<InvalidPlaylistNameException>();
    }

    [Fact]
    public void Playlist__WithNameLongerThanMax_ThrowsInvalidPlaylistName()
    {
        var tooLong = new string('a', Playlist.MaxNameLength + 1);

        var act = () => new Playlist(Guid.NewGuid(), tooLong);

        act.Should().Throw<InvalidPlaylistNameException>();
    }

    [Fact]
    public void AddTrack_OnEmptyPlaylist_AddsAtFirstPosition()
    {
        var playlist = NewPlaylist();
        var trackId = Guid.NewGuid();

        playlist.AddTrack(trackId);

        playlist.Items.Should().ContainSingle()
            .Which.Should().Match<PlaylistItem>(i => i.TrackId == trackId && i.Position == 1);
    }

    [Fact]
    public void AddTrack_MultipleTimes_AssignsSequentialPositions()
    {
        var playlist = NewPlaylist();

        playlist.AddTrack(Guid.NewGuid());
        playlist.AddTrack(Guid.NewGuid());
        playlist.AddTrack(Guid.NewGuid());

        playlist.Items.Select(i => i.Position).Should().Equal(1, 2, 3);
    }

    [Fact]
    public void AddTrack_WhenTrackAlreadyPresent_ThrowsDuplicateTrack()
    {
        var playlist = NewPlaylist();
        var trackId = Guid.NewGuid();
        playlist.AddTrack(trackId);

        var act = () => playlist.AddTrack(trackId);

        act.Should().Throw<DuplicateTrackException>();
    }

    [Fact]
    public void AddTrack_WhenPlaylistIsFull_ThrowsCapacityExceeded()
    {
        var playlist = NewPlaylist();
        for (var i = 0; i < Playlist.MaxTracks; i++)
            playlist.AddTrack(Guid.NewGuid());

        var act = () => playlist.AddTrack(Guid.NewGuid());

        act.Should().Throw<PlaylistCapacityExceededException>();
    }

    [Fact]
    public void RemoveTrack_WhenPresent_RemovesItAndClosesPositionGap()
    {
        var playlist = NewPlaylist();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var third = Guid.NewGuid();
        playlist.AddTrack(first);
        playlist.AddTrack(second);
        playlist.AddTrack(third);

        playlist.RemoveTrack(second);

        playlist.Items.Should().HaveCount(2);
        playlist.Items.Select(i => i.TrackId).Should().Equal(first, third);
        playlist.Items.Select(i => i.Position).Should().Equal(1, 2);
    }

    [Fact]
    public void RemoveTrack_WhenNotPresent_ThrowsTrackNotInPlaylist()
    {
        var playlist = NewPlaylist();

        var act = () => playlist.RemoveTrack(Guid.NewGuid());

        act.Should().Throw<TrackNotInPlaylistException>();
    }

    [Fact]
    public void Rename_WithValidName_UpdatesName()
    {
        var playlist = NewPlaylist();

        playlist.Rename("MPB Classica");

        playlist.Name.Should().Be("MPB Classica");
    }

    [Fact]
    public void Rename_WithBlankName_ThrowsAndKeepsOriginalName()
    {
        var playlist = NewPlaylist();

        var act = () => playlist.Rename("  ");

        act.Should().Throw<InvalidPlaylistNameException>();
        playlist.Name.Should().Be("Rock Nacional");
    }
}
