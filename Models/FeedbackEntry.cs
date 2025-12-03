using System;

namespace ML_2025.Models
{
    public class FeedbackEntry
    {
        public DateTime Timestamp { get; set; }
        public string Text { get; set; } = string.Empty;

        public string PredictedLabel { get; set; } = string.Empty;

        public float Probability { get; set; }
        public float Score { get; set; }

        public bool? IsUseful { get; set; }
    }
}