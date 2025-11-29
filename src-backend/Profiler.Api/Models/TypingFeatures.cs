
namespace Profiler.Api.Models
{
    public class TypingFeatures
    {
        
        // Średni czas trzymania klawisza (ms)
        public float MeanDwellTime { get; set; } 
        
        // Średni czas przelotu między klawiszami (ms)
        public float MeanFlightTime { get; set; } 
        
        // Szybkość pisania (znaki na minutę)
        public float TypingSpeedKPM { get; set; } 

        // --- Statystyki Szczegółowe (Mikro) ---
        
        // Słownik: "klawisz" -> średni czas trzymania (np. "a": 120, "space": 90)
        public Dictionary<string, float> KeyDwellTimes { get; set; } = new();

        // Słownik: "klawisz1-klawisz2" -> średni czas przelotu (np. "t-h": 50, "e-r": 60)
        // To jest najważniejsze dla identyfikacji użytkownika!
        public Dictionary<string, float> DigraphFlightTimes { get; set; } = new();
    }
}