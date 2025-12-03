using System;

namespace ML_2025.Models
{
    public enum TaskPriority
    {
        Alta = 0,
        Media = 1,
        Baixa = 2
    }

    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public TaskPriority Priority { get; set; }

        public string SentimentPositive { get; set; } = string.Empty;
        public float SentimentProbability { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DayOfWeek Day => DueDate.DayOfWeek;
    }
}