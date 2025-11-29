using Profiler.Api.abstractions;
using Profiler.Api.Entities;
using Profiler.Api.Models;

namespace Profiler.Api.Services
{
    public class FeatureExtractorService : IFeatureExtractorService
    {
        private const int MaxValidIntervalMs = 2000;

        public ProfilingModelInput ExtractFeatures(List<KeystrokeEvent> rawEvents, string userId = null)
        {
            if (rawEvents == null || rawEvents.Count < 2)
                return new ProfilingModelInput();

            var sortedEvents = rawEvents.OrderBy(x => x.Timestamp).ToList();

            // Słowniki tymczasowe do zbierania danych
            var keyDwellSums = new Dictionary<string, List<float>>();
            var digraphFlightSums = new Dictionary<string, List<float>>();
            var activeKeys = new Dictionary<string, long>();

            var validDwellTimes = new List<float>();
            var validFlightTimes = new List<float>();

            // --- 1. Analiza surowych danych (Logika identyczna jak wcześniej) ---
            
            // DWELL TIME
            foreach (var ev in sortedEvents)
            {
                string key = ev.Key.ToLower();
                if (key == " ") key = "Space"; // Ujednolicenie spacji

                if (ev.Type == "keydown")
                {
                    activeKeys[key] = ev.Timestamp;
                }
                else if (ev.Type == "keyup" && activeKeys.ContainsKey(key))
                {
                    long duration = ev.Timestamp - activeKeys[key];
                    activeKeys.Remove(key);

                    if (duration > 0 && duration < MaxValidIntervalMs)
                    {
                        validDwellTimes.Add(duration);
                        if (!keyDwellSums.ContainsKey(key)) keyDwellSums[key] = new List<float>();
                        keyDwellSums[key].Add(duration);
                    }
                }
            }

            // FLIGHT TIME
            var downEvents = sortedEvents.Where(x => x.Type == "keydown").ToList();
            for (int i = 0; i < downEvents.Count - 1; i++)
            {
                var current = downEvents[i];
                var next = downEvents[i + 1];
                long flight = next.Timestamp - current.Timestamp;

                if (flight > 0 && flight < MaxValidIntervalMs)
                {
                    validFlightTimes.Add(flight);
                    
                    string k1 = current.Key.ToLower(); 
                    string k2 = next.Key.ToLower();
                    if (k1 == " ") k1 = "Space";
                    if (k2 == " ") k2 = "Space";

                    string digraph = $"{k1}-{k2}"; // format "t-h"

                    if (!digraphFlightSums.ContainsKey(digraph)) digraphFlightSums[digraph] = new List<float>();
                    digraphFlightSums[digraph].Add(flight);
                }
            }

            // --- 2. Budowanie płaskiego obiektu (Mapowanie na 50 cech) ---
            
            var input = new ProfilingModelInput
            {
                UserId = userId ?? "Unknown",
                MeanDwellTime = validDwellTimes.Any() ? (float)validDwellTimes.Average() : 0,
                MeanFlightTime = validFlightTimes.Any() ? (float)validFlightTimes.Average() : 0,
            };

            // Obliczanie KPM
            double totalMins = (sortedEvents.Last().Timestamp - sortedEvents.First().Timestamp) / 60000.0;
            if (totalMins > 0) input.TypingSpeedKPM = (float)((sortedEvents.Count / 2) / totalMins);

            // Helper: Pobiera średnią dla klucza lub zwraca średnią globalną (fallback)
            float GetDwell(string k) => 
                keyDwellSums.ContainsKey(k.ToLower()) ? (float)keyDwellSums[k.ToLower()].Average() : input.MeanDwellTime;

            float GetFlight(string d) => 
                digraphFlightSums.ContainsKey(d) ? (float)digraphFlightSums[d].Average() : input.MeanFlightTime;

            // Mapowanie Dwell Time (5 kluczowych)
            input.Dwell_Space = GetDwell("Space");
            input.Dwell_E = GetDwell("e");
            input.Dwell_T = GetDwell("t");
            input.Dwell_A = GetDwell("a");
            input.Dwell_O = GetDwell("o");

            // Mapowanie Flight Time (42 digramy)
            // Używamy helpera GetFlight, który wstawi MeanFlightTime jeśli digram nie wystąpił
            input.Flight_TH = GetFlight("t-h");
            input.Flight_HE = GetFlight("h-e");
            input.Flight_IN = GetFlight("i-n");
            input.Flight_ER = GetFlight("e-r");
            input.Flight_AN = GetFlight("a-n");
            input.Flight_RE = GetFlight("r-e");
            input.Flight_ND = GetFlight("n-d");
            input.Flight_AT = GetFlight("a-t");
            input.Flight_ON = GetFlight("o-n");
            input.Flight_NT = GetFlight("n-t");
            input.Flight_HA = GetFlight("h-a");
            input.Flight_ES = GetFlight("e-s");
            input.Flight_ST = GetFlight("s-t");
            input.Flight_EN = GetFlight("e-n");
            input.Flight_ED = GetFlight("e-d");
            input.Flight_TO = GetFlight("t-o");
            input.Flight_IT = GetFlight("i-t");
            input.Flight_OU = GetFlight("o-u");
            input.Flight_EA = GetFlight("e-a");
            input.Flight_HI = GetFlight("h-i");
            input.Flight_IS = GetFlight("i-s");
            input.Flight_OR = GetFlight("o-r");
            input.Flight_TI = GetFlight("t-i");
            input.Flight_AS = GetFlight("a-s");
            input.Flight_TE = GetFlight("t-e");
            input.Flight_ET = GetFlight("e-t");
            input.Flight_NG = GetFlight("n-g");
            input.Flight_OF = GetFlight("o-f");
            input.Flight_AL = GetFlight("a-l");
            input.Flight_DE = GetFlight("d-e");
            input.Flight_SE = GetFlight("s-e");
            input.Flight_LE = GetFlight("l-e");
            input.Flight_SA = GetFlight("s-a");
            input.Flight_SI = GetFlight("s-i");
            input.Flight_AR = GetFlight("a-r");
            input.Flight_VE = GetFlight("v-e");
            input.Flight_RA = GetFlight("r-a");
            input.Flight_LD = GetFlight("l-d");
            input.Flight_UR = GetFlight("u-r");
            input.Flight_IE = GetFlight("i-e");
            input.Flight_NE = GetFlight("n-e");
            input.Flight_ME = GetFlight("m-e");

            return input;
        }
    }
}