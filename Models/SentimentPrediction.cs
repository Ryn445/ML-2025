using Microsoft.ML.Data;
using System;

namespace ML_2025.Models
{
    public class SentimentPrediction
    {
        [ColumnName("PredictedPriority")]
        public string PredictedLabel { get; set; } = string.Empty;

        [ColumnName("Probability")]
        public float Probability { get; set; }

        [ColumnName("Score")]
        public float[] Score { get; set; } = Array.Empty<float>();
    }
}