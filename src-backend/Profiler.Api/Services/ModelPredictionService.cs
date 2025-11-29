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
    }

    public class ModelPredictionService : IModelPredictionService
    {
        private readonly MLContext _mlContext;
        private ITransformer _trainedModel;
        private PredictionEngine<ProfilingModelInput, ProfilingPrediction> _predictionEngine;
        private readonly string _modelPath = Path.Combine(AppContext.BaseDirectory, "user_typing_model.zip");

        public ModelPredictionService()
        {
            _mlContext = new MLContext();
            LoadModel();
        }

        private void LoadModel()
        {
            if (File.Exists(_modelPath))
            {
                _trainedModel = _mlContext.Model.Load(_modelPath, out var modelInputSchema);
                _predictionEngine = _mlContext.Model.CreatePredictionEngine<ProfilingModelInput, ProfilingPrediction>(_trainedModel);
            }
        }

        public IdentificationResult IdentifyUser(ProfilingModelInput features)
        {
            if (_predictionEngine == null)
            {
                LoadModel();
                if (_predictionEngine == null)
                    return new IdentificationResult { PredictedUser = "ModelNotReady", Confidence = 0 };
            }

            var prediction = _predictionEngine.Predict(features);

            float maxScore = prediction.Score.Max();
            
            return new IdentificationResult
            {
                PredictedUser = prediction.PredictedUser,
                Confidence = maxScore,
                IsAuthenticated = maxScore > 0.90 
            };
        }
    }
}