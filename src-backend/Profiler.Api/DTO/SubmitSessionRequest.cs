using Profiler.Api.Entities; // Potrzebne dla KeystrokeEvent

namespace Profiler.Api.Dto 
{
    public class SubmitSessionRequest
    {
        // Nick użytkownika (wymagane przy zapisie, ignorowane przy identyfikacji)
        public string UserId { get; set; }
        
        // Platforma (np. "Chrome Desktop")
        public string Platform { get; set; }

        // To jest ta lista, którą zbierasz w Reactcie
        public List<KeystrokeEvent> Events { get; set; }
    }
}