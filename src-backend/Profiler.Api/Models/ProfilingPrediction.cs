using Microsoft.ML.Data;

namespace Profiler.Api.Models
{
    public class ProfilingPrediction
    {
        // Przewidziany Nick użytkownika
        [ColumnName("PredictedLabel")]
        public string PredictedUser { get; set; }

        // Tablica pewności dla wszystkich użytkowników.
        // Żeby wiedzieć, na ile model jest pewny, musimy wziąć max z tej tablicy.
        public float[] Score { get; set; }
    }
}