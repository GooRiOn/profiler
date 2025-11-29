using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Profiler.Api.DAL;
using Profiler.Api.Entities;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize] 
        [HttpPost("session")]
        public async Task<IActionResult> SubmitSession([FromBody] SubmitSessionRequest request)
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value 
                           ?? User.FindFirst("unique_name")?.Value;

            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var session = new TypingSession
            {
                Id = Guid.NewGuid(),
                UserId = username, 
                Platform = request.Platform,
                RawDataJson = JsonSerializer.Serialize(request.Events),
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.TypingSessions.Add(session);
            await _dbContext.SaveChangesAsync();

            return Ok(new { Message = "Sesja zapisana dla użytkownika: " + username });
        }

        [HttpPost("train")]
        public IActionResult TrainModel()
        {
            try
            {
                _trainingService.TrainAndSaveModel();
                return Ok(new { Message = "Model został wytrenowany pomyślnie." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpPost("identify")]
        public IActionResult IdentifyUser([FromBody] SubmitSessionRequest request)
        {
            if (request.Events == null || request.Events.Count < 5)
                return BadRequest("Za mało danych, by kogoś rozpoznać.");

            var features = _featureExtractor.ExtractFeatures(request.Events);

            var result = _predictionService.IdentifyUser(features);

            if (result.IsAuthenticated)
            {
                return Ok(new 
                { 
                    User = result.PredictedUser, 
                    Confidence = result.Confidence * 100, 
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