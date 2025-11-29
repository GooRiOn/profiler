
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
        
        private readonly string _modelPath = Path.Combine(AppContext.BaseDirectory, "user_typing_model.zip");

        public ModelTrainingService(ProfilerDbContext dbContext, IFeatureExtractorService featureExtractor)
        {
            _dbContext = dbContext;
            _featureExtractor = featureExtractor;
            _mlContext = new MLContext(seed: 0); 
        }

        public void TrainAndSaveModel()
        {
            var sessions = _dbContext.TypingSessions
                .Where(x => x.UserId != null && x.UserId != "Unknown")
                .ToList();

            if (sessions.Count < 5)
                throw new Exception("Za mało danych do treningu. Potrzeba minimum 5 sesji.");

            var trainingData = new List<ProfilingModelInput>();
            foreach (var session in sessions)
            {
                var rawEvents = JsonSerializer.Deserialize<List<KeystrokeEvent>>(session.RawDataJson);
                var features = _featureExtractor.ExtractFeatures(rawEvents, session.UserId);
                trainingData.Add(features);
            }

            IDataView dataView = _mlContext.Data.LoadFromEnumerable(trainingData);

            var featureColumnNames = typeof(ProfilingModelInput)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(float))
                .Select(p => p.Name)
                .ToArray();

            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey(outputColumnName: "Label", inputColumnName: "Label")
                .Append(_mlContext.Transforms.Concatenate("Features", featureColumnNames))
                .Append(_mlContext.MulticlassClassification.Trainers.OneVersusAll(
                    binaryEstimator: _mlContext.BinaryClassification.Trainers.FastTree(
                        numberOfLeaves: 20, 
                        numberOfTrees: 100, 
                        learningRate: 0.2)))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(outputColumnName: "PredictedLabel"));

            var model = pipeline.Fit(dataView);

            _mlContext.Model.Save(model, dataView.Schema, _modelPath);
        }
    }
}