using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.ML;
using Microsoft.ML;
using ML_2025.Models;
using ML_2025.Services;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var env = builder.Environment;
var dataFolder = Path.Combine(env.ContentRootPath, "MLModels");
Directory.CreateDirectory(dataFolder);

var modelPath = Path.Combine(dataFolder, "sentiment_model.zip");

if (!File.Exists(modelPath))
{
    ModelBuilder.Treinar(dataFolder);
}

builder.Services.AddPredictionEnginePool<SentimentData, SentimentPrediction>()
    .FromFile(
        modelName: "PriorityAnalysis",
        filePath: modelPath,
        watchForChanges: false);

builder.Services.AddSingleton<CalendarService>();
builder.Services.AddSingleton<PredictionService>();
builder.Services.AddSingleton<FeedbackService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();