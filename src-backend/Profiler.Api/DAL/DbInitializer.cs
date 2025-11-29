using System.Text.Json;
using Profiler.Api.Entities;

namespace Profiler.Api.DAL
{
    public static class DbInitializer
    {
        // Pula długich tekstów (> 25 słów) do losowania
        private static readonly List<string> SampleTexts = new()
        {
            "The quick brown fox jumps over the lazy dog but the dog was not really lazy it was just tired from running all day long in the beautiful park under the bright sun.",
            "Software development is not just about writing code it is about solving problems and making lives better for people who use the applications we build with passion and dedication every single day.",
            "To be or not to be that is the question whether 'tis nobler in the mind to suffer the slings and arrows of outrageous fortune or to take arms against a sea of troubles.",
            "In the middle of the journey of our life I found myself within a dark woods where the straight way was lost and the path was hidden beneath the shadows of the ancient trees.",
            "Modern web applications require a robust backend and a responsive frontend to ensure that users have a seamless experience regardless of the device or network conditions they are currently using."
        };

        public static void Initialize(ProfilerDbContext context)
        {
            context.Database.EnsureCreated();

            // Jeśli baza nie jest pusta, wychodzimy
            if (context.TypingSessions.Any())
            {
                return;
            }

            var sessions = new List<TypingSession>();
            var random = new Random();

            // Definicja użytkowników i ich charakterystyki
            // baseDelay: średni czas (ms) między akcjami (im mniejszy, tym szybszy użytkownik)
            // variance: jak bardzo "szarpie" rytm (im większe, tym bardziej nieregularne pisanie)
            var users = new[]
            {
                new { Nick = "test1", BaseDelay = 40, Variance = 5 },   // Bardzo szybki, stabilny (Pro)
                new { Nick = "test2", BaseDelay = 70, Variance = 15 },  // Szybki, lekko chaotyczny
                new { Nick = "test3", BaseDelay = 100, Variance = 10 }, // Średni
                new { Nick = "test4", BaseDelay = 140, Variance = 30 }, // Wolny, niestabilny
                new { Nick = "test5", BaseDelay = 200, Variance = 50 }  // Bardzo wolny (Senior/Dziadek)
            };

            foreach (var user in users)
            {
                // Generujemy po 10 sesji dla każdego użytkownika
                for (int i = 0; i < 10; i++)
                {
                    // Pobieramy tekst cyklicznie lub losowo
                    string textToType = SampleTexts[i % SampleTexts.Count];

                    sessions.Add(CreateDummySession(
                        user.Nick, 
                        textToType, 
                        user.BaseDelay, 
                        user.Variance, 
                        random
                    ));
                }
            }

            context.TypingSessions.AddRange(sessions);
            context.SaveChanges();
        }

        private static TypingSession CreateDummySession(string userId, string text, int baseDelay, int variance, Random random)
        {
            var events = new List<KeystrokeEvent>();
            long currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            foreach (char c in text)
            {
                // Symulacja DWELL TIME (wciśnięcie klawisza)
                // Czas trzymania klawisza to zazwyczaj 50-150ms niezależnie od prędkości pisania
                int dwellTime = 80 + random.Next(-20, 20); 

                events.Add(new KeystrokeEvent
                {
                    Key = c.ToString(),
                    Type = "keydown",
                    Timestamp = currentTime
                });

                // Przesuwamy czas o czas trzymania
                currentTime += dwellTime;

                events.Add(new KeystrokeEvent
                {
                    Key = c.ToString(),
                    Type = "keyup",
                    Timestamp = currentTime
                });

                // Symulacja FLIGHT TIME (przerwa do następnego klawisza)
                // To tutaj najbardziej widać różnicę między użytkownikami (baseDelay)
                int flightTime = baseDelay + random.Next(-variance, variance);
                
                // Zabezpieczenie, żeby nie cofać się w czasie przy dużym variance
                if (flightTime < 5) flightTime = 5; 

                currentTime += flightTime;
            }

            return new TypingSession
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Platform = "Desktop", // Zakładamy, że testują na PC
                CreatedAt = DateTime.UtcNow,
                RawDataJson = JsonSerializer.Serialize(events)
            };
        }
    }
}