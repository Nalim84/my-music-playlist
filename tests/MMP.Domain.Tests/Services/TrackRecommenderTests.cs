using MMP.Domain.Entities;

namespace MMP.Domain.Tests.Services;

public class TrackRecommenderTests
{
    private static Track Seed() =>
        new("Mr. Brightside", "The Killers", "Rock", 222, 2004);

    private static Track SameGenreOnly() =>
        new("Everlong", "Foo Fighters", "Rock", 250, 1997);

    private static Track SameArtistOnly() =>
        new("Somebody Told Me", "The Killers", "Alternative Rock", 197, 2004);

    private static Track SameEraOnly() =>
        new("The Pretender", "Foo Fighters", "Alternative Rock", 269, 2007);

    private static Track PerfectMatch() =>
        new("When You Were Young", "The Killers", "Rock", 220, 2006);

    private static Track Unrelated() =>
        new("Enter Sandman", "Metallica", "Thrash Metal", 331, 1991);

    [Fact]
    public void Recommend_WithEmptyPlaylist_ReturnsNothing()
    {
        var result = TrackRecommender.Recommend([], [SameGenreOnly(), Unrelated()]);

        result.Should().BeEmpty(
            "there are no tracks in the playlist to use as a recommendation basis");
    }

    [Fact]
    public void Recommend_NeverSuggestsTrackAlreadyInThePlaylist()
    {
        var seed = Seed();

        var result = TrackRecommender.Recommend([seed], [seed, SameGenreOnly()]);

        result.Should().NotContain(r => r.Track.Id == seed.Id);
    }

    [Fact]
    public void Recommend_ScoresGenreMatchAboveArtistMatch()
    {
        var genre = SameGenreOnly();
        var artist = SameArtistOnly();

        var result = TrackRecommender.Recommend([Seed()], [artist, genre]);

        result.Single(r => r.Track.Id == genre.Id).Score
            .Should().Be(TrackRecommender.GenreMatchScore);

        result.Single(r => r.Track.Id == artist.Id).Score
            .Should().Be(TrackRecommender.ArtistMatchScore);

        result[0].Track.Id.Should().Be(
            genre.Id,
            "genre match has a higher score than artist match");
    }

    [Fact]
    public void Recommend_GivesEraBonusForNearbyReleaseYear()
    {
        var era = SameEraOnly();

        var result = TrackRecommender.Recommend([Seed()], [era]);

        result.Single().Score.Should().Be(TrackRecommender.SimilarEraScore);
    }

    [Fact]
    public void Recommend_AccumulatesEveryMatchingCriterion()
    {
        var perfect = PerfectMatch();

        var result = TrackRecommender.Recommend([Seed()], [perfect]);

        result.Single().Score.Should().Be(
            TrackRecommender.GenreMatchScore +
            TrackRecommender.ArtistMatchScore +
            TrackRecommender.SimilarEraScore);
    }

    [Fact]
    public void Recommend_ExcludesTracksWithNoAffinity()
    {
        var result = TrackRecommender.Recommend([Seed()], [Unrelated()]);

        result.Should().BeEmpty(
            "a track with a score of zero is not a recommendation");
    }

    [Fact]
    public void Recommend_ExplainsWhyEachTrackWasSuggested()
    {
        var result = TrackRecommender.Recommend([Seed()], [PerfectMatch()]);

        result.Single().Reasons.Should().HaveCount(3);
    }

    [Fact]
    public void Recommend_BreaksScoreTiesByTitleSoOutputIsDeterministic()
    {
        // Same genre, same score; ordering must be determined by title.
        var zeta = new Track("Zeta", "Foo Fighters", "Rock", 180, 2000);
        var alfa = new Track("Alfa", "The Killers", "Rock", 180, 2000);

        var result = TrackRecommender.Recommend([Seed()], [zeta, alfa]);

        result.Select(r => r.Track.Title)
            .Should().Equal("Alfa", "Zeta");
    }

    [Fact]
    public void Recommend_RespectsTheRequestedLimit()
    {
        Track[] catalog =
        [
            new("A", "The Killers", "Rock", 180, 2000),
            new("B", "Foo Fighters", "Rock", 180, 2000),
            new("C", "The Killers", "Rock", 180, 2000)
        ];

        var result = TrackRecommender.Recommend([Seed()], catalog, limit: 2);

        result.Should().HaveCount(2);
    }

    [Fact]
    public void Recommend_MatchesGenreIgnoringCase()
    {
        var upper = new Track(
            "Desafinado",
            "Foo Fighters",
            "ROCK",
            180,
            2000);

        var result = TrackRecommender.Recommend([Seed()], [upper]);

        result.Should().ContainSingle();
    }
}
