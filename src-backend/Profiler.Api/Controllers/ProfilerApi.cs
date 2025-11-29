using Microsoft.AspNetCore.Mvc;
using Profiler.Api.DAL;
using Profiler.Api.Entities;
using System.Text.Json;
using Profiler.Api.abstractions;
using Profiler.Api.Dto;

namespace Profiler.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfilerController : ControllerBase
    {
        private readonly ProfilerDbContext _dbContext;
        private readonly IFeatureExtractorService _featureExtractor;
        private readonly IModelTrainingService _trainingService;
        private readonly IModelPredictionService _predictionService;

        public ProfilerController(
            ProfilerDbContext dbContext,
            IFeatureExtractorService featureExtractor,
            IModelTrainingService trainingService,
            IModelPredictionService predictionService)
        {
            _dbContext = dbContext;
            _featureExtractor = featureExtractor;
            _trainingService = trainingService;
            _predictionService = predictionService;
        }

        // 1. ZAPIS SESJI (Gdy użytkownik jest zalogowany)
        // POST: api/profiler/session
        [HttpPost("session")]
        public async Task<IActionResult> SubmitSession([FromBody] SubmitSessionRequest request)
        {
            if (request.Events == null || request.Events.Count < 10)
                return BadRequest("Zbyt krótka sesja, aby ją zapisać.");

            var session = new TypingSession
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId ?? "Anonymous",
                Platform = request.Platform ?? "Unknown",
                CreatedAt = DateTime.UtcNow,
                // Serializacja listy zdarzeń do JSON-a (baza PostgreSQL)
                RawDataJson = JsonSerializer.Serialize(request.Events)
            };

            _dbContext.TypingSessions.Add(session);
            await _dbContext.SaveChangesAsync();

            return Ok(new { Message = "Sesja zapisana." });
        }

        // 2. TRENOWANIE MODELU (Administrator lub Cron)
        // POST: api/profiler/train
        [HttpPost("train")]
        public IActionResult TrainModel()
        {
            try
            {
                // To może chwilę potrwać, w produkcji robi się to w tle (BackgroundService)
                _trainingService.TrainAndSaveModel();
                return Ok(new { Message = "Model został wytrenowany pomyślnie." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // 3. IDENTYFIKACJA (Tryb Incognito)
        // POST: api/profiler/identify
        [HttpPost("identify")]
        public IActionResult IdentifyUser([FromBody] SubmitSessionRequest request)
        {
            if (request.Events == null || request.Events.Count < 5)
                return BadRequest("Za mało danych, by kogoś rozpoznać.");

            // Krok 1: Zamień surowe klawisze na wektor 50 cech
            var features = _featureExtractor.ExtractFeatures(request.Events);

            // Krok 2: Zapytaj model ML, kto to jest
            var result = _predictionService.IdentifyUser(features);

            if (result.IsAuthenticated)
            {
                return Ok(new 
                { 
                    User = result.PredictedUser, 
                    Confidence = result.Confidence * 100, // Procenty
                    Message = $"Rozpoznano użytkownika: {result.PredictedUser}"
                });
            }
            else
            {
                return Ok(new 
                { 
                    User = "Unknown", 
                    Confidence = result.Confidence * 100,
                    Message = "Nie udało się rozpoznać użytkownika z wystarczającą pewnością."
                });
            }
        }
    }
}