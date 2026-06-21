using ChaletBooking.Core.Entities;
using ChaletBooking.Web.Services.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ChaletBooking.Web.Services
{
    public class SentimentAnalysisService : ISentimentAnalysisService
    {
        private static readonly string[] StrongNegativePhrases =
        {
            "very bad", "so bad", "bad experience", "worst", "terrible", "awful",
            "horrible", "disgusting", "dirty", "never again", "waste of money",
            "too expensive", "overpriced", "poor service", "not worth", "disappointed"
        };

        private static readonly string[] StrongPositivePhrases =
        {
            "very good", "excellent", "amazing", "awesome", "perfect", "great experience",
            "clean", "friendly staff", "worth it", "highly recommend", "loved it"
        };

        private readonly ILogger<SentimentAnalysisService> _logger;
        private readonly string _modelPath;
        private readonly string _modelVersionPath;
        private readonly string _datasetPath;
        private PredictionEngine<ReviewInput, ReviewPrediction>? _predictionEngine;
        private readonly object _lock = new();
        private const string CurrentModelVersion = "2";

        private class ReviewInput
        {
            public bool Label { get; set; }
            public string Text { get; set; } = string.Empty;
        }

        private class ReviewPrediction
        {
            [ColumnName("PredictedLabel")]
            public bool PredictedLabel { get; set; }
            public float Probability { get; set; }
            public float Score { get; set; }
        }

        public SentimentAnalysisService(IWebHostEnvironment env, ILogger<SentimentAnalysisService> logger)
        {
            _logger = logger;
            _modelPath = Path.Combine(env.WebRootPath, "data", "sentiment-model.zip");
            _modelVersionPath = Path.Combine(env.WebRootPath, "data", "sentiment-model.version");
            _datasetPath = Path.Combine(env.WebRootPath, "data", "hotel-reviews.csv");

            InitializeModel();
        }

        private void InitializeModel()
        {
            try
            {
                var mlContext = new MLContext(seed: 42);

                if (File.Exists(_modelPath) && HasCurrentModelVersion())
                {
                    _logger.LogInformation("Loading existing sentiment model from {Path}", _modelPath);
                    var loadedModel = mlContext.Model.Load(_modelPath, out _);
                    _predictionEngine = mlContext.Model.CreatePredictionEngine<ReviewInput, ReviewPrediction>(loadedModel);
                    _logger.LogInformation("Sentiment model loaded successfully.");
                    return;
                }

                if (File.Exists(_modelPath))
                {
                    _logger.LogInformation("Existing sentiment model is outdated. Retraining from dataset.");
                }

                if (!File.Exists(_datasetPath))
                {
                    _logger.LogWarning("Hotel reviews dataset not found at {Path}. Sentiment analysis disabled.", _datasetPath);
                    return;
                }

                _logger.LogInformation("Training sentiment model from dataset...");
                TrainAndSaveModel(mlContext);
                _logger.LogInformation("Sentiment model trained and saved to {Path}", _modelPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize sentiment analysis model.");
            }
        }

        private void TrainAndSaveModel(MLContext mlContext)
        {
            var samples = new List<ReviewInput>();

            using var parser = new TextFieldParser(_datasetPath);
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            if (parser.EndOfData) return;

            var headers = parser.ReadFields();
            if (headers == null) return;

            int ratingIdx = Array.FindIndex(headers, h => string.Equals(h, "reviews.rating", StringComparison.OrdinalIgnoreCase));
            int textIdx = Array.FindIndex(headers, h => string.Equals(h, "reviews.text", StringComparison.OrdinalIgnoreCase));

            if (ratingIdx < 0 || textIdx < 0)
            {
                _logger.LogError("Could not find required columns 'reviews.rating' or 'reviews.text' in dataset.");
                return;
            }

            while (!parser.EndOfData)
            {
                string[]? columns;
                try
                {
                    columns = parser.ReadFields();
                }
                catch (MalformedLineException ex)
                {
                    _logger.LogWarning(ex, "Skipping malformed CSV line {LineNumber} in sentiment dataset.", ex.LineNumber);
                    continue;
                }

                if (columns == null || columns.Length <= Math.Max(ratingIdx, textIdx)) continue;

                var ratingStr = columns[ratingIdx]?.Trim();
                var text = columns[textIdx]?.Trim();

                if (string.IsNullOrWhiteSpace(text)) continue;
                if (!float.TryParse(ratingStr, NumberStyles.Float, CultureInfo.InvariantCulture, out float rating)) continue;
                if (rating >= 2.5f && rating < 4.0f) continue;

                samples.Add(new ReviewInput
                {
                    Label = rating >= 4.0f,
                    Text = text
                });
            }

            if (samples.Count == 0)
            {
                _logger.LogError("No training samples parsed from dataset.");
                return;
            }

            var balancedSamples = BalanceSamples(samples);
            _logger.LogInformation(
                "Parsed {Count} training samples. Balanced training set size: {BalancedCount} ({Positive} positive / {Negative} negative).",
                samples.Count,
                balancedSamples.Count,
                balancedSamples.Count(s => s.Label),
                balancedSamples.Count(s => !s.Label));

            var data = mlContext.Data.LoadFromEnumerable(balancedSamples);
            var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.1);

            var pipeline = mlContext.Transforms.Text
                .FeaturizeText("Features", nameof(ReviewInput.Text))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                    labelColumnName: "Label",
                    featureColumnName: "Features"));

            var model = pipeline.Fit(split.TrainSet);

            var predictions = model.Transform(split.TestSet);
            var metrics = mlContext.BinaryClassification.Evaluate(predictions, labelColumnName: "Label");
            _logger.LogInformation(
                "Sentiment model metrics: Accuracy={Accuracy:F3}, AUC={Auc:F3}, F1={F1:F3}",
                metrics.Accuracy,
                metrics.AreaUnderRocCurve,
                metrics.F1Score);

            mlContext.Model.Save(model, data.Schema, _modelPath);
            File.WriteAllText(_modelVersionPath, CurrentModelVersion);

            _predictionEngine = mlContext.Model.CreatePredictionEngine<ReviewInput, ReviewPrediction>(model);
        }

        public SentimentResult AnalyzeSentiment(string text, int? rating = null)
        {
            if (_predictionEngine == null || string.IsNullOrWhiteSpace(text))
            {
                return new SentimentResult { Score = 0.5, Label = "Neutral" };
            }

            lock (_lock)
            {
                var input = new ReviewInput { Text = text };
                var prediction = _predictionEngine.Predict(input);

                double score = BlendScore(prediction.Probability, text, rating);
                string label = score switch
                {
                    >= 0.60f => "Positive",
                    <= 0.40f => "Negative",
                    _ => "Neutral"
                };

                return new SentimentResult { Score = Math.Round(score, 4), Label = label };
            }
        }

        private static double BlendScore(double modelScore, string text, int? rating)
        {
            var normalizedText = NormalizeText(text);
            double adjustedScore = modelScore;

            if (ContainsAny(normalizedText, StrongNegativePhrases))
            {
                adjustedScore -= 0.28;
            }

            if (ContainsAny(normalizedText, StrongPositivePhrases))
            {
                adjustedScore += 0.20;
            }

            if (rating.HasValue)
            {
                adjustedScore = rating.Value switch
                {
                    <= 1 => adjustedScore - 0.30,
                    2 => adjustedScore - 0.18,
                    4 => adjustedScore + 0.12,
                    >= 5 => adjustedScore + 0.22,
                    _ => adjustedScore
                };
            }

            return Math.Clamp(adjustedScore, 0.0, 1.0);
        }

        private static bool ContainsAny(string text, IEnumerable<string> phrases)
        {
            return phrases.Any(text.Contains);
        }

        private static string NormalizeText(string text)
        {
            var normalized = text.ToLowerInvariant();
            normalized = Regex.Replace(normalized, @"[^\p{L}\p{N}\s]", " ");
            normalized = Regex.Replace(normalized, @"\s+", " ").Trim();
            return normalized;
        }

        public string GenerateSummary(IEnumerable<ChaletReview> approvedReviews)
        {
            var reviews = approvedReviews.ToList();
            if (reviews.Count == 0) return string.Empty;

            double avgRating = Math.Round(reviews.Average(r => r.Rating), 1);
            int total = reviews.Count;

            var labeled = reviews.Where(r => r.SentimentLabel != null).ToList();
            if (labeled.Count == 0)
            {
                return $"Based on {total} review{(total == 1 ? "" : "s")}. Average rating: {avgRating}/5.";
            }

            int positive = labeled.Count(r => r.SentimentLabel == "Positive");
            int neutral = labeled.Count(r => r.SentimentLabel == "Neutral");
            int negative = labeled.Count(r => r.SentimentLabel == "Negative");

            int posPercent = (int)Math.Round(positive * 100.0 / labeled.Count);
            int negPercent = (int)Math.Round(negative * 100.0 / labeled.Count);

            if (posPercent >= 70)
                return $"Guests love this chalet! {posPercent}% positive reviews. Average rating: {avgRating}/5.";
            if (negPercent >= 50)
                return $"This chalet needs improvement — {negPercent}% negative feedback. Average rating: {avgRating}/5.";

            int neuPercent = (int)Math.Round(neutral * 100.0 / labeled.Count);
            return $"Mixed reviews — {posPercent}% positive, {neuPercent}% neutral. Average rating: {avgRating}/5.";
        }

        private bool HasCurrentModelVersion()
        {
            if (!File.Exists(_modelVersionPath)) return false;

            var savedVersion = File.ReadAllText(_modelVersionPath).Trim();
            return string.Equals(savedVersion, CurrentModelVersion, StringComparison.Ordinal);
        }

        private static List<ReviewInput> BalanceSamples(List<ReviewInput> samples)
        {
            var positive = samples.Where(s => s.Label).ToList();
            var negative = samples.Where(s => !s.Label).ToList();

            if (positive.Count == 0 || negative.Count == 0)
            {
                return samples;
            }

            int targetCount = Math.Min(positive.Count, negative.Count);
            var rng = new Random(42);

            return positive
                .OrderBy(_ => rng.Next())
                .Take(targetCount)
                .Concat(negative.OrderBy(_ => rng.Next()).Take(targetCount))
                .OrderBy(_ => rng.Next())
                .ToList();
        }
    }
}
