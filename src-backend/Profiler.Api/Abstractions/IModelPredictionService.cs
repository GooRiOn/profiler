using Profiler.Api.Models;
using Profiler.Api.Services;

namespace Profiler.Api.abstractions
{
    public interface IModelPredictionService
    {
        /// <summary>
        /// Dokonuje identyfikacji użytkownika na podstawie wektora cech.
        /// </summary>
        /// <param name="features">Obliczone cechy (Dwell Time, Flight Time)</param>
        /// <returns>Wynik identyfikacji wraz z poziomem pewności.</returns>
        IdentificationResult IdentifyUser(ProfilingModelInput features);
    }
}