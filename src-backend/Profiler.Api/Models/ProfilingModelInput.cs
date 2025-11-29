using Microsoft.ML.Data;

namespace Profiler.Api.Models
{
    public class ProfilingModelInput
    {
        // To jest to, co przewidujemy (Label) - czyli Nick użytkownika
        [ColumnName("Label")]
        public string UserId { get; set; }

        // --- 1. GLOBALNE (3 cechy) ---
        public float MeanDwellTime { get; set; }
        public float MeanFlightTime { get; set; }
        public float TypingSpeedKPM { get; set; }

        // --- 2. DWELL TIME dla najczęstszych klawiszy (5 cech) ---
        // Space jest najważniejsza - każdy ma inny rytm spacji
        public float Dwell_Space { get; set; }
        public float Dwell_E { get; set; }
        public float Dwell_T { get; set; }
        public float Dwell_A { get; set; }
        public float Dwell_O { get; set; }

        // --- 3. FLIGHT TIME dla najczęstszych digramów (42 cechy) ---
        // Kolejność wg częstotliwości występowania w angielskim
        public float Flight_TH { get; set; }
        public float Flight_HE { get; set; }
        public float Flight_IN { get; set; }
        public float Flight_ER { get; set; }
        public float Flight_AN { get; set; }
        public float Flight_RE { get; set; }
        public float Flight_ND { get; set; }
        public float Flight_AT { get; set; }
        public float Flight_ON { get; set; }
        public float Flight_NT { get; set; }
        public float Flight_HA { get; set; }
        public float Flight_ES { get; set; }
        public float Flight_ST { get; set; }
        public float Flight_EN { get; set; }
        public float Flight_ED { get; set; }
        public float Flight_TO { get; set; }
        public float Flight_IT { get; set; }
        public float Flight_OU { get; set; }
        public float Flight_EA { get; set; }
        public float Flight_HI { get; set; }
        public float Flight_IS { get; set; }
        public float Flight_OR { get; set; }
        public float Flight_TI { get; set; }
        public float Flight_AS { get; set; }
        public float Flight_TE { get; set; }
        public float Flight_ET { get; set; }
        public float Flight_NG { get; set; }
        public float Flight_OF { get; set; }
        public float Flight_AL { get; set; }
        public float Flight_DE { get; set; }
        public float Flight_SE { get; set; }
        public float Flight_LE { get; set; }
        public float Flight_SA { get; set; }
        public float Flight_SI { get; set; }
        public float Flight_AR { get; set; }
        public float Flight_VE { get; set; }
        public float Flight_RA { get; set; }
        public float Flight_LD { get; set; }
        public float Flight_UR { get; set; }
        public float Flight_IE { get; set; }
        public float Flight_NE { get; set; }
        public float Flight_ME { get; set; } 
    }
}