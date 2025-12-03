using System;
using System.Linq;
using ML_2025.Models;
using System.Collections.Generic;

namespace ML_2025.Services
{
    public class CalendarService
    {
        public DateTime InferDate(string text, TaskPriority priority, List<TaskItem> activeTasks)
        {
            text = text.ToLowerInvariant();
            var today = DateTime.Today;

            if (text.Contains("hoje")) return today;
            if (text.Contains("amanhã") || text.Contains("amanha")) return today.AddDays(1);

            DayOfWeek? explicitDay = null;

            if (text.Contains("segunda")) explicitDay = DayOfWeek.Monday;
            else if (text.Contains("terça") || text.Contains("terca")) explicitDay = DayOfWeek.Tuesday;
            else if (text.Contains("quarta")) explicitDay = DayOfWeek.Wednesday;
            else if (text.Contains("quinta")) explicitDay = DayOfWeek.Thursday;
            else if (text.Contains("sexta")) explicitDay = DayOfWeek.Friday;
            else if (text.Contains("sábado") || text.Contains("sabado")) explicitDay = DayOfWeek.Saturday;
            else if (text.Contains("domingo")) explicitDay = DayOfWeek.Sunday;

            if (explicitDay.HasValue)
            {
                var targetDay = explicitDay.Value;

                int daysUntilTarget = ((int)targetDay - (int)today.DayOfWeek + 7) % 7;

                if (text.Contains("próxima semana") || text.Contains("proxima semana"))
                {
                    daysUntilTarget += 7;
                }

                return today.AddDays(daysUntilTarget);
            }

            var dayToBalance = GetBalancedDayOfWeek(activeTasks);

            int diff = (int)dayToBalance - (int)today.DayOfWeek;

            if (diff < 0)
            {
                diff += 7;
            }

            return today.AddDays(diff);
        }

        private DayOfWeek GetBalancedDayOfWeek(List<TaskItem> activeTasks)
        {
            var dias = Enum.GetValues(typeof(DayOfWeek)).Cast<DayOfWeek>();

            var diaComMenosTarefas = dias
                .Select(d => new {
                    Dia = d,
                    Count = activeTasks.Count(t => t.DueDate.DayOfWeek == d && t.DueDate.Date >= DateTime.Today && t.Priority == TaskPriority.Alta) * 2
                          + activeTasks.Count(t => t.DueDate.DayOfWeek == d && t.DueDate.Date >= DateTime.Today && t.Priority == TaskPriority.Media) * 1
                })
                .OrderBy(x => x.Count)
                .ThenBy(x => x.Dia)
                .First()
                .Dia;

            return diaComMenosTarefas;
        }
    }
}