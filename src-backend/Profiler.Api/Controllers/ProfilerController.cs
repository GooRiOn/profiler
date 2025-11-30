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

            return Ok(new { message = "Session saved for user: " + username });
        }

        [HttpPost("train")]
        public IActionResult TrainModel()
        {
            try
            {
                _trainingService.TrainAndSaveModel();
                return Ok(new { message = "Model trained successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("identify")]
        public IActionResult IdentifyUser([FromBody] SubmitSessionRequest request)
        {
            if (request.Events == null || request.Events.Count < 5)
                return BadRequest(new { message = "Not enough data to identify user." });

            var features = _featureExtractor.ExtractFeatures(request.Events);

            var result = _predictionService.IdentifyUser(features);

            return Ok(new IdentifyResponseDto
            {
                User = result.IsAuthenticated ? result.PredictedUser : "Unknown",
                Confidence = result.Confidence * 100,
                Message = result.IsAuthenticated
                    ? $"Identified user: {result.PredictedUser}"
                    : "Could not identify user with sufficient confidence."
            });
        }
    }
}
