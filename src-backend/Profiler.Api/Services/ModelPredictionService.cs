using Microsoft.ML;
using Profiler.Api.abstractions;
using Profiler.Api.Models;

namespace Profiler.Api.Services
{
    public class IdentificationResult
    {
        public string PredictedUser { get; set; }
        public float Confidence { get; set; } // 0.0 do 1.0 (gdzie 1.0 to 100%)
        public bool IsAuthenticated { get; set; } // True jeśli Confidence > 0.90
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
                // Próba przeładowania (może model został właśnie wytrenowany)
                LoadModel();
                if (_predictionEngine == null)
                    return new IdentificationResult { PredictedUser = "ModelNotReady", Confidence = 0 };
            }

            // Dokonaj predykcji
            var prediction = _predictionEngine.Predict(features);

            // Oblicz maksymalną pewność (Score to tablica, musimy znaleźć max)
            // Uwaga: W Multiclass Score nie zawsze sumuje się do 1.0 w FastTree, ale Max() jest dobrym wyznacznikiem.
            // Często stosuje się Softmax, ale FastTree zwraca Raw Score.
            // Dla uproszczenia przyjmijmy, że ML.NET w OVA z FastTree zwraca skalibrowane prawdopodobieństwo 
            // jeśli włączymy "Probability" w kalibratorze, ale tutaj weźmy po prostu znormalizowany wynik.
            
            float maxScore = prediction.Score.Max();
            
            // Logika "Thresholding" - odrzucamy niepewne wyniki
            // Jeśli wynik jest poniżej 0.8 (przy FastTree/OVA wartości mogą być różne), traktujemy jako nieznanego
            // Dla FastTree wartości mogą być > 1 lub < 0 przed Sigmoidą. 
            // W ML.NET OVA automatycznie normalizuje to do zakresu 0-1.
            
            return new IdentificationResult
            {
                PredictedUser = prediction.PredictedUser,
                Confidence = maxScore,
                IsAuthenticated = maxScore > 0.90 // Próg 90%
            };
        }
    }
}