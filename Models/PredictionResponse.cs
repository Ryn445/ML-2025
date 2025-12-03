using Microsoft.ML.Data;

namespace ML_2025.Models
{
    public class PredictionResponse
    {
        public string PredictedLabel { get; set; } = string.Empty;

        public float Probability { get; set; }

        public float Score { get; set; }
    }
}