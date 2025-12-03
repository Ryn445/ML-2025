using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ML_2025.Models;
using Microsoft.ML.Data;
using ML_2025.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ML_2025.Pages
{
    public class IndexModel : PageModel
    {
        private readonly PredictionService _predictionService;
        private readonly FeedbackService _feedbackService;
        private readonly CalendarService _calendarService;

        public IndexModel(PredictionService predictionService, FeedbackService feedbackService, CalendarService calendarService)
        {
            _predictionService = predictionService;
            _feedbackService = feedbackService;
            _calendarService = calendarService;
        }

        public static List<TaskItem> Tasks { get; set; } = new List<TaskItem>();

        [BindProperty]
        public string TaskText { get; set; } = string.Empty;

        public PredictionResponse? LastPrediction { get; set; }
        public bool HasPrediction => LastPrediction != null;

        public Dictionary<DayOfWeek, List<TaskItem>> TasksByDay { get; set; } =
            new Dictionary<DayOfWeek, List<TaskItem>>();

        public DayOfWeek[] OrderedDays { get; set; } = new DayOfWeek[7];

        public void OnGet()
        {
            BuildTasksByDay();
        }

        public async Task<IActionResult> OnPostAddAsync()
        {
            if (string.IsNullOrWhiteSpace(TaskText))
            {
                BuildTasksByDay();
                return Page();
            }

            var inputTasks = TaskText
                .Split(new[] { "---", "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .ToList();

            PredictionResponse? currentPrediction = null;

            foreach (var singleTaskText in inputTasks)
            {
                var prediction = await _predictionService.PredictPriorityAsync(singleTaskText);
                currentPrediction = prediction;

                TaskPriority priority = TaskPriority.Media;
                Enum.TryParse(prediction.PredictedLabel, true, out priority);

                var dueDate = _calendarService.InferDate(singleTaskText, priority, Tasks);

                float maxProbability = prediction.Score;

                var task = new TaskItem
                {
                    Description = singleTaskText,
                    Priority = priority,
                    DueDate = dueDate,
                    SentimentPositive = prediction.PredictedLabel,
                    SentimentProbability = maxProbability,
                    CreatedAt = DateTime.Now
                };

                Tasks.Add(task);

                _feedbackService.LogRequest(new FeedbackEntry
                {
                    Timestamp = task.CreatedAt,
                    Text = task.Description,
                    PredictedLabel = task.SentimentPositive,
                    Probability = task.SentimentProbability,
                    Score = prediction.Score,
                    IsUseful = null
                });
            }

            LastPrediction = currentPrediction;

            Tasks = Tasks
                .OrderBy(t => t.DueDate)
                .ThenBy(t => t.Priority)
                .ThenByDescending(t => t.CreatedAt)
                .ToList();

            TaskText = string.Empty;

            BuildTasksByDay();

            return Page();
        }

        public IActionResult OnPostFeedback(Guid id, bool isCorrect)
        {
            var task = Tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
            {
                _feedbackService.LogRequest(new FeedbackEntry
                {
                    Timestamp = DateTime.Now,
                    Text = task.Description,
                    PredictedLabel = task.SentimentPositive,
                    Probability = task.SentimentProbability,
                    Score = task.SentimentProbability,
                    IsUseful = isCorrect
                });
            }

            BuildTasksByDay();
            return Page();
        }

        private void BuildTasksByDay()
        {
            TasksByDay = Enum.GetValues(typeof(DayOfWeek))
                .Cast<DayOfWeek>()
                .ToDictionary(
                    d => d,
                    d => Tasks.Where(t => t.Day == d && t.DueDate.Date >= DateTime.Today)
                                        .OrderBy(t => t.Priority)
                                        .ThenByDescending(t => t.CreatedAt)
                                        .ToList()
                );

            var todayDay = DateTime.Today.DayOfWeek;
            int startIndex = (int)todayDay;

            for (int i = 0; i < 7; i++)
            {
                OrderedDays[i] = (DayOfWeek)((startIndex + i) % 7);
            }
        }
    }
}