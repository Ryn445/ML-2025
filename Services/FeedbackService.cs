using Microsoft.AspNetCore.Hosting;
using ML_2025.Models;
using System.Globalization;
using System.IO;

namespace ML_2025.Services
{
    public class FeedbackService
    {
        private readonly string _dataFolder;
        private readonly string _allRequestsPath;
        private readonly string _usefulRequestsPath;

        public FeedbackService(IWebHostEnvironment env)
        {
            _dataFolder = Path.Combine(env.ContentRootPath, "MLModels");
            Directory.CreateDirectory(_dataFolder);

            _allRequestsPath = Path.Combine(_dataFolder, "all_requests.csv");
            _usefulRequestsPath = Path.Combine(_dataFolder, "useful_requests.csv");
        }

        public void LogRequest(FeedbackEntry entry)
        {
            AppendEntry(_allRequestsPath, entry);

            if (entry.IsUseful.HasValue)
            {
                AppendEntry(_usefulRequestsPath, entry);
            }
        }

        private void AppendEntry(string path, FeedbackEntry entry)
        {
            var exists = File.Exists(path);

            using var writer = new StreamWriter(path, append: true);
            if (!exists)
            {
                writer.WriteLine("Timestamp,Text,PredictedLabel,Probability,Score,IsUseful");
            }

            var ts = entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            var label = entry.PredictedLabel;

            var prob = entry.Probability.ToString(CultureInfo.InvariantCulture);
            var score = entry.Score.ToString(CultureInfo.InvariantCulture);
            var useful = entry.IsUseful.HasValue
                ? (entry.IsUseful.Value ? "true" : "false")
                : "";

            var safeText = entry.Text.Replace("\"", "'");

            writer.WriteLine($"\"{ts}\",\"{safeText}\",\"{label}\",{prob},{score},{useful}");
        }
    }
}