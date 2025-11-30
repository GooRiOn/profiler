using Microsoft.Extensions.Caching.Memory;
using Profiler.Api.abstractions;

namespace Profiler.Api.Services
{
    public class IdentificationSessionService : IIdentificationSessionService
    {
        private readonly IMemoryCache _cache;

        public IdentificationSessionService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public (string BestUser, float Confidence, int SamplesCount) AddEvidence(string sessionId, string[] allLabels, float[] newScores)
        {
            var history = _cache.GetOrCreate(sessionId, entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromMinutes(5);
                return new List<float[]>();
            });

            if (history == null) history = new List<float[]>();

            int safeLength = Math.Min(allLabels.Length, newScores.Length);

            if (newScores.Length > safeLength) 
            {
                newScores = newScores.Take(safeLength).ToArray();
            }

            history.Add(newScores);

            float[] averagedScores = new float[safeLength];

            foreach (var scoreArray in history)
            {
                for (int i = 0; i < safeLength && i < scoreArray.Length; i++)
                {
                    averagedScores[i] += scoreArray[i];
                }
            }

            for (int i = 0; i < safeLength; i++)
            {
                averagedScores[i] /= history.Count;
            }

            if (averagedScores.Length == 0) return ("Unknown", 0f, 0);

            float maxScore = averagedScores.Max();
            int maxIndex = Array.IndexOf(averagedScores, maxScore);

            if (maxIndex >= allLabels.Length) return ("Unknown", 0f, history.Count);

            return (allLabels[maxIndex], maxScore, history.Count);
        }
    }
}