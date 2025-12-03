using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using Microsoft.ML.Transforms.Text;
using ML_2025.Models;
using System.IO;

namespace ML_2025.Services
{
    public static class ModelBuilder
    {
        public static void Treinar(string pastaModelos)
        {
            var ml = new MLContext(seed: 1);

            var data = ml.Data.LoadFromTextFile<SentimentData>(
                Path.Combine(pastaModelos, "sentiment.csv"),
                hasHeader: true,
                separatorChar: ',');

            var split = ml.Data.TrainTestSplit(data, testFraction: 0.2, seed: 1);

            var pipeline =
                ml.Transforms.Conversion.MapValueToKey("LabelKey", nameof(SentimentData.Label))

                .Append(ml.Transforms.Text.FeaturizeText("Features", nameof(SentimentData.Text)))

                .Append(ml.MulticlassClassification.Trainers.SdcaMaximumEntropy(
                    new SdcaMaximumEntropyMulticlassTrainer.Options
                    {
                        LabelColumnName = "LabelKey",
                        FeatureColumnName = "Features",
                        MaximumNumberOfIterations = 50
                    }
                ))
                .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedPriority", "PredictedLabel"))
                .Append(ml.Transforms.CopyColumns("Score", "Score"));

            var model = pipeline.Fit(split.TrainSet);

            var caminhoModelo = Path.Combine(pastaModelos, "sentiment_model.zip");
            ml.Model.Save(model, split.TrainSet.Schema, caminhoModelo);
        }
    }
}