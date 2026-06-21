using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Web.Services.Interface;
using ChaletBooking.Core.Utilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ChaletBooking.Web.Services
{
    public class ReviewSentimentBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ISentimentAnalysisService _sentimentService;
        private readonly ILogger<ReviewSentimentBackgroundService> _logger;

        public ReviewSentimentBackgroundService(
            IServiceScopeFactory scopeFactory,
            ISentimentAnalysisService sentimentService,
            ILogger<ReviewSentimentBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _sentimentService = sentimentService;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Initial delay to let app fully start
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessPendingSentimentAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during sentiment processing cycle.");
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }

        private async Task ProcessPendingSentimentAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var reviewService = scope.ServiceProvider.GetRequiredService<IReviewService>();

            var pending = unitOfWork.ChaletReview
                .GetAll(r => r.SentimentScore == null && r.Status != ReviewStatus.Rejected)
                .ToList();

            if (pending.Count == 0) return;

            _logger.LogInformation("Processing sentiment for {Count} review(s).", pending.Count);

            var affectedChalets = pending.Select(r => r.ChaletId).Distinct().ToList();

            foreach (var review in pending)
            {
                if (stoppingToken.IsCancellationRequested) break;

                var result = _sentimentService.AnalyzeSentiment(review.ReviewText, review.Rating);
                review.SentimentScore = result.Score;
                review.SentimentLabel = result.Label;
                unitOfWork.ChaletReview.Update(review);
            }

            unitOfWork.Save();

            // Refresh summaries for affected chalets (only approved reviews matter for summary)
            foreach (var chaletId in affectedChalets)
            {
                if (stoppingToken.IsCancellationRequested) break;
                reviewService.RefreshSummary(chaletId);
            }
        }
    }
}
