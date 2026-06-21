using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.Services.Interface;
using ChaletBooking.Web.ViewModels;

namespace ChaletBooking.Web.Controllers
{
    public class ReviewController : BaseController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReviewService _reviewService;
        private readonly IMemoryCache _cache;

        public ReviewController(IUnitOfWork unitOfWork, IReviewService reviewService, IMemoryCache cache)
            : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _reviewService = reviewService;
            _cache = cache;
        }

        [HttpGet]
        public IActionResult GetReviews(int chaletId, int page = 1)
        {
            const int pageSize = 10;

            if (page == 1 && _cache.TryGetValue($"ReviewFirstPage_{chaletId}", out object cached))
            {
                return Json(cached);
            }

            var all = _unitOfWork.ChaletReview
                .GetAll(r => r.ChaletId == chaletId && r.Status == ReviewStatus.Approved)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            int total = all.Count;
            var reviews = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new
                {
                    r.Id,
                    r.GuestName,
                    r.Rating,
                    r.ReviewText,
                    r.SentimentLabel,
                    r.AdminReply,
                    adminReplyDate = r.AdminReplyDate.HasValue ? r.AdminReplyDate.Value.ToString("MMM dd, yyyy") : null,
                    createdAt = r.CreatedAt.ToString("MMM dd, yyyy")
                })
                .ToList();

            var result = new { data = reviews, total, page, pageSize, totalPages = (int)Math.Ceiling(total / (double)pageSize) };

            if (page == 1)
            {
                _cache.Set($"ReviewFirstPage_{chaletId}", result,
                    new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromHours(1)));
            }

            return Json(result);
        }

        [HttpGet]
        public IActionResult GetSummary(int chaletId)
        {
            var summary = _reviewService.GetCachedSummary(chaletId);
            if (summary == null)
                return Json(new { totalReviews = 0, averageRating = 0.0, sentimentSummary = (string?)null });

            return Json(new
            {
                summary.TotalReviews,
                summary.AverageRating,
                summary.PositivePercent,
                summary.NeutralPercent,
                summary.NegativePercent,
                summary.SentimentSummary
            });
        }

        [HttpPost]
        [EnableRateLimiting("ReviewSubmission")]
        public IActionResult Submit(ReviewSubmitVM model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = "Invalid data: " + string.Join("; ", errors) });
            }

            try
            {
                var review = new ChaletReview
                {
                    ChaletId = model.ChaletId,
                    BookingId = model.BookingId,
                    GuestName = model.GuestName,
                    Rating = model.Rating,
                    ReviewText = model.ReviewText,
                    Status = ReviewStatus.Pending,
                    CreatedAt = DateTime.Now
                };

                _unitOfWork.ChaletReview.Add(review);
                _unitOfWork.Save();

                return Json(new { success = true, message = "Thank you! Your review has been submitted and is awaiting approval." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Server error: " + ex.InnerException?.Message ?? ex.Message });
            }
        }
    }
}
