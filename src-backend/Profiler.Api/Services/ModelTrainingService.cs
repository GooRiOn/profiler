
using System.Reflection;
using System.Text.Json;
using Microsoft.ML;
using Profiler.Api.abstractions;
using Profiler.Api.DAL;
using Profiler.Api.Entities;
using Profiler.Api.Models;

namespace Profiler.Api.Services
{
    public class ModelTrainingService : IModelTrainingService
    {
        private readonly ProfilerDbContext _dbContext;
        private readonly IFeatureExtractorService _featureExtractor;
        private readonly MLContext _mlContext;
        
        // Ścieżka gdzie zapiszemy wytrenowany model
        private readonly string _modelPath = Path.Combine(AppContext.BaseDirectory, "user_typing_model.zip");

        public ModelTrainingService(ProfilerDbContext dbContext, IFeatureExtractorService featureExtractor)
        {
            _dbContext = dbContext;
            _featureExtractor = featureExtractor;
            _mlContext = new MLContext(seed: 0); // Seed 0 dla powtarzalności wyników
        }

        public void TrainAndSaveModel()
        {
            // 1. Pobierz dane treningowe z bazy (tylko te, które mają UserId - pomijamy incognito)
            var sessions = _dbContext.TypingSessions
                .Where(x => x.UserId != null && x.UserId != "Unknown")
                .ToList();

            if (sessions.Count < 5)
                throw new Exception("Za mało danych do treningu. Potrzeba minimum 5 sesji.");

            // 2. Przekształć surowe JSONy w wektory cech (Inputy)
            var trainingData = new List<ProfilingModelInput>();
            foreach (var session in sessions)
            {
                var rawEvents = JsonSerializer.Deserialize<List<KeystrokeEvent>>(session.RawDataJson);
                var features = _featureExtractor.ExtractFeatures(rawEvents, session.UserId);
                trainingData.Add(features);
            }

            // 3. Załaduj dane do ML.NET
            IDataView dataView = _mlContext.Data.LoadFromEnumerable(trainingData);

            // 4. Budowanie Pipeline'u
            // a) Pobierz nazwy wszystkich kolumn typu float (nasze 50 cech) dynamicznie
            var featureColumnNames = typeof(ProfilingModelInput)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(float))
                .Select(p => p.Name)
                .ToArray();

            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey(outputColumnName: "Label", inputColumnName: "Label")
                // Łączymy wszystkie 50 cech w jeden wektor "Features"
                .Append(_mlContext.Transforms.Concatenate("Features", featureColumnNames))
                // Algorytm: OneVersusAll z FastTree (bardzo wysoka skuteczność)
                .Append(_mlContext.MulticlassClassification.Trainers.OneVersusAll(
                    binaryEstimator: _mlContext.BinaryClassification.Trainers.FastTree(
                        numberOfLeaves: 20, 
                        numberOfTrees: 100, 
                        learningRate: 0.2)))
                // Mapujemy liczbę z powrotem na String (Nick użytkownika)
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(outputColumnName: "PredictedLabel"));

            // 5. Trenowanie modelu
            var model = pipeline.Fit(dataView);

            // 6. Zapis modelu do pliku
            _mlContext.Model.Save(model, dataView.Schema, _modelPath);
        }
    }
}