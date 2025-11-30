using Microsoft.ML;
using Profiler.Api.abstractions;
using Profiler.Api.Models;

namespace Profiler.Api.Services
{
    public class IdentificationResult
    {
        public string PredictedUser { get; set; }
        public float Confidence { get; set; } 
        public bool IsAuthenticated { get; set; }
        public float[] AllProbabilities { get; set; }
    }

    public class ModelPredictionService : IModelPredictionService
    {
        private readonly MLContext _mlContext;
        private readonly ILogger<ModelPredictionService> _logger;
        private ITransformer _trainedModel;
        private PredictionEngine<ProfilingModelInput, ProfilingPrediction> _predictionEngine;
        private readonly string _modelPath = Path.Combine(AppContext.BaseDirectory, "user_typing_model.zip");
        private readonly object _lock = new object();

        public ModelPredictionService(ILogger<ModelPredictionService> logger)
        {
            _mlContext = new MLContext();
            _logger = logger;
            LoadModel();
        }

        private void LoadModel()
        {
            lock (_lock)
            {
                if (File.Exists(_modelPath))
                {
                    try
                    {
                        _trainedModel = _mlContext.Model.Load(_modelPath, out var modelInputSchema);
                        _predictionEngine = _mlContext.Model.CreatePredictionEngine<ProfilingModelInput, ProfilingPrediction>(_trainedModel);
                        _logger.LogInformation("Model loaded successfully.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to load model.");
                    }
                }
                else
                {
                    _logger.LogWarning($"Model file not found at: {_modelPath}");
                }
            }
        }

        public void ReloadModel()
        {
            LoadModel();
        }

        public IdentificationResult IdentifyUser(ProfilingModelInput features)
        {
            lock (_lock)
            {
                if (_predictionEngine == null)
                {
                    LoadModel();
                    if (_predictionEngine == null)
                    {
                        return new IdentificationResult { PredictedUser = "ModelNotReady", Confidence = 0, AllProbabilities = Array.Empty<float>() };
                    }
                }

                var prediction = _predictionEngine.Predict(features);
                var probabilities = Softmax(prediction.Score);
                float maxScore = probabilities.Max();

                return new IdentificationResult
                {
                    PredictedUser = prediction.PredictedUser,
                    Confidence = maxScore,
                    IsAuthenticated = maxScore > 0.90f,
                    AllProbabilities = probabilities
                };
            }
        }

        private float[] Softmax(float[] scores)
        {
            var exp = scores.Select(x => Math.Exp(x)).ToArray();
            var sum = exp.Sum();
            if (sum == 0) return scores;
            return exp.Select(x => (float)(x / sum)).ToArray();
        }
    }
}