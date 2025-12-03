using Microsoft.Extensions.ML;
using ML_2025.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ML_2025.Services
{
    public class PredictionService
    {
        private readonly PredictionEnginePool<SentimentData, SentimentPrediction> _engine;

        public PredictionService(PredictionEnginePool<SentimentData, SentimentPrediction> engine)
        {
            _engine = engine;
        }

        public Task<PredictionResponse> PredictPriorityAsync(string text)
        {
            var prediction = _engine.Predict(
                "PriorityAnalysis",
                new SentimentData { Text = text });

            float maxProbability = (prediction.Score != null && prediction.Score.Length > 0)
                                               ? prediction.Score.Max()
                                               : 0f;

            var response = new PredictionResponse
            {
                PredictedLabel = prediction.PredictedLabel,
                Probability = maxProbability,
                Score = maxProbability
            };

            return Task.FromResult(response);
        }
    }
}