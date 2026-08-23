using MMP.Domain.Entities;

namespace MMP.Domain.Services
{
    public static class TrackRecommender
    {
        public const int GenreMatchScore = 3;
        public const int ArtistMatchScore = 2;
        public const int SimilarEraScore = 1;
        public const int EraToleranceYears = 3;
        public const int DefaultLimit = 10;

        public static IReadOnlyList<TrackRecommendation> Recommend(
            IReadOnlyCollection<Track> playlistTracks,
            IReadOnlyCollection<Track> catalog,
            int limit = DefaultLimit)
        {
            if (playlistTracks.Count == 0)
                return [];

            var averageYear = playlistTracks.Average(t => t.ReleaseYear);
            var recommendations = new List<TrackRecommendation>();

            foreach (var candidate in catalog)
            {
                if (playlistTracks.Any(t => t.Id == candidate.Id))
                    continue;

                var score = 0;
                var reasons = new List<string>();

                if (playlistTracks.Any(t => Same(t.Genre, candidate.Genre)))
                {
                    score += GenreMatchScore;
                    reasons.Add($"Same genre as your playlist ({candidate.Genre})");
                }

                if (playlistTracks.Any(t => Same(t.Artist, candidate.Artist)))
                {
                    score += ArtistMatchScore;
                    reasons.Add($"You already listen to {candidate.Artist}");
                }

                if (Math.Abs(candidate.ReleaseYear - averageYear) <= EraToleranceYears)
                {
                    score += SimilarEraScore;
                    reasons.Add($"From the same era ({candidate.ReleaseYear})");
                }

                // Score zero not recommend.
                if (score > 0)
                    recommendations.Add(new TrackRecommendation(candidate, score, reasons));
            }

            return recommendations
                .OrderByDescending(r => r.Score)
                .ThenBy(r => r.Track.Title, StringComparer.OrdinalIgnoreCase)
                .Take(limit)
                .ToList();
        }

        private static bool Same(string a, string b) => 
            string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }
}
