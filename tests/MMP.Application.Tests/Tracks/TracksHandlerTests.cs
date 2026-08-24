using FluentAssertions;
using MMP.Application.Abstractions.Persistence;
using MMP.Application.Common.Exceptions;
using MMP.Application.Tracks.Handlers;
using MMP.Application.Tracks.Operations;
using MMP.Domain.Entities;
using MMP.Domain.Services;
using NSubstitute;

namespace MMP.Application.Tests.Tracks;

public class SearchTracksHandlerTests
{
    private readonly ITrackRepository _tracks = Substitute.For<ITrackRepository>();

    private SearchTracksHandler Handler => new(_tracks);

    private static Track AnyTrack() =>
        new("Mr. Brightside", "The Killers", "Rock", 222, 2004);

    [Fact]
    public async Task Handle_ReturnsPagedResultWithTotals()
    {
        _tracks.SearchAsync(
            "killers",
            1,
            20,
            Arg.Any<CancellationToken>())
            .Returns([AnyTrack()]);

        _tracks.CountAsync(
            "killers",
            Arg.Any<CancellationToken>())
            .Returns(45);

        var result = await Handler.Handle(
            new SearchTracksQuery("killers", 1, 20));

        result.Items.Should().ContainSingle();
        result.TotalCount.Should().Be(45);
        result.TotalPages.Should().Be(
            3,
            "45 items with a page size of 20 result in 3 pages");
        result.Items[0].Title.Should().Be("Mr. Brightside");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task Handle_NormalizesInvalidPageToFirstPage(int page)
    {
        await Handler.Handle(
            new SearchTracksQuery(null, page, 20));

        await _tracks.Received(1).SearchAsync(
            null,
            1,
            20,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ClampsPageSizeToAllowedMaximum()
    {
        await Handler.Handle(
            new SearchTracksQuery(null, 1, 5000));

        await _tracks.Received(1).SearchAsync(
            null,
            1,
            SearchTracksHandler.MaxPageSize,
            Arg.Any<CancellationToken>());
    }
}

public class GetRecommendationsHandlerTests
{
    private readonly IPlaylistRepository _playlists =
        Substitute.For<IPlaylistRepository>();

    private readonly ITrackRepository _tracks =
        Substitute.For<ITrackRepository>();

    private readonly Guid _ownerId = Guid.NewGuid();

    private GetRecommendationsHandler Handler =>
        new(_playlists, _tracks);

    [Fact]
    public async Task Handle_ReturnsScoredAndExplainedRecommendations()
    {
        var seed = new Track(
            "Mr. Brightside",
            "The Killers",
            "Rock",
            222,
            2004);

        var candidate = new Track(
            "Everlong",
            "Foo Fighters",
            "Rock",
            250,
            1997);

        var playlist = new Playlist(
            _ownerId,
            "International Rock Classics");

        playlist.AddTrack(seed.Id);

        _playlists.GetByIdAsync(
            playlist.Id,
            Arg.Any<CancellationToken>())
            .Returns(playlist);

        _tracks.GetByIdsAsync(
            Arg.Any<IEnumerable<Guid>>(),
            Arg.Any<CancellationToken>())
            .Returns([seed]);

        _tracks.ListAllAsync(
            Arg.Any<CancellationToken>())
            .Returns([seed, candidate]);

        var result = await Handler.Handle(
            new GetRecommendationsQuery(
                playlist.Id,
                _ownerId,
                10));

        result.Should().ContainSingle();
        result[0].Track.Title.Should().Be("Everlong");
        result[0].Track.Artist.Should().Be("Foo Fighters");
        result[0].Track.Genre.Should().Be("Rock");
        result[0].Score.Should().Be(TrackRecommender.GenreMatchScore);
        result[0].Reasons.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Handle_WhenRequesterIsNotTheOwner_ThrowsNotFound()
    {
        var playlist = new Playlist(
            _ownerId,
            "International Rock Classics");

        _playlists.GetByIdAsync(
            playlist.Id,
            Arg.Any<CancellationToken>())
            .Returns(playlist);

        var act = () => Handler.Handle(
            new GetRecommendationsQuery(
                playlist.Id,
                Guid.NewGuid(),
                10));

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WithEmptyPlaylist_ReturnsNothingWithoutAccessingCatalog()
    {
        var playlist = new Playlist(
            _ownerId,
            "Empty Rock Playlist");

        _playlists.GetByIdAsync(
            playlist.Id,
            Arg.Any<CancellationToken>())
            .Returns(playlist);

        _tracks.GetByIdsAsync(
            Arg.Any<IEnumerable<Guid>>(),
            Arg.Any<CancellationToken>())
            .Returns([]);

        var result = await Handler.Handle(
            new GetRecommendationsQuery(
                playlist.Id,
                _ownerId,
                10));

        result.Should().BeEmpty();

        await _tracks.DidNotReceive()
            .ListAllAsync(Arg.Any<CancellationToken>());
    }
}