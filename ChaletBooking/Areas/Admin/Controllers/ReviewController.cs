using System;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.Services.Interface;
using ChaletBooking.Web.ViewModels;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator)]
    public class ReviewController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReviewService _reviewService;

        public ReviewController(IUnitOfWork unitOfWork, IReviewService reviewService)
        {
            _unitOfWork = unitOfWork;
            _reviewService = reviewService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            var review = _unitOfWork.ChaletReview.Get(
                r => r.Id == id, includeProperties: "Chalet");

            if (review == null) return NotFound();

            return View(new ReviewAdminVM { Review = review });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(int id)
        {
            var review = _unitOfWork.ChaletReview.Get(r => r.Id == id);
            if (review == null)
                return Json(new { success = false });

            review.Status = ReviewStatus.Approved;
            _unitOfWork.ChaletReview.Update(review);
            _unitOfWork.Save();
            _reviewService.InvalidateCache(review.ChaletId);
            _reviewService.RefreshSummary(review.ChaletId);

            bool isAr = CultureInfo.CurrentCulture.Name.StartsWith("ar");
            TempData["success"] = isAr ? "تمت الموافقة على المراجعة." : "Review approved.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(int id)
        {
            var review = _unitOfWork.ChaletReview.Get(r => r.Id == id);
            if (review == null)
                return Json(new { success = false });

            review.Status = ReviewStatus.Rejected;
            _unitOfWork.ChaletReview.Update(review);
            _unitOfWork.Save();
            _reviewService.InvalidateCache(review.ChaletId);

            bool isAr = CultureInfo.CurrentCulture.Name.StartsWith("ar");
            TempData["success"] = isAr ? "تم رفض المراجعة." : "Review rejected.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reply(ReviewAdminVM vm)
        {
            if (string.IsNullOrWhiteSpace(vm.ReplyText))
            {
                bool isArLang = CultureInfo.CurrentCulture.Name.StartsWith("ar");
                TempData["error"] = isArLang ? "الرد لا يمكن أن يكون فارغاً." : "Reply cannot be empty.";
                return RedirectToAction(nameof(Details), new { id = vm.Review.Id });
            }

            var review = _unitOfWork.ChaletReview.Get(r => r.Id == vm.Review.Id);
            if (review == null) return NotFound();

            review.AdminReply = vm.ReplyText;
            review.AdminReplyDate = DateTime.Now;
            _unitOfWork.ChaletReview.Update(review);
            _unitOfWork.Save();
            _reviewService.InvalidateCache(review.ChaletId);

            bool isAr = CultureInfo.CurrentCulture.Name.StartsWith("ar");
            TempData["success"] = isAr ? "تم إرسال الرد بنجاح." : "Reply submitted successfully.";
            return RedirectToAction(nameof(Details), new { id = review.Id });
        }

        #region API CALLS

        [HttpGet]
        public IActionResult GetAll(string? status, int? chaletId)
        {
            var query = _unitOfWork.ChaletReview.GetAll(includeProperties: "Chalet");

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ReviewStatus>(status, out var parsedStatus))
                query = query.Where(r => r.Status == parsedStatus);

            if (chaletId.HasValue)
                query = query.Where(r => r.ChaletId == chaletId.Value);

            var data = query.OrderByDescending(r => r.CreatedAt).Select(r => new
            {
                r.Id,
                r.GuestName,
                r.Rating,
                reviewText = r.ReviewText.Length > 80 ? r.ReviewText[..80] + "…" : r.ReviewText,
                r.SentimentScore,
                r.SentimentLabel,
                status = r.Status.ToString(),
                chaletName = r.Chalet.Name,
                chaletNameAr = r.Chalet.NameAr,
                createdAt = r.CreatedAt.ToString("yyyy-MM-dd")
            }).ToList();

            return Json(new { data });
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var review = _unitOfWork.ChaletReview.Get(r => r.Id == id);
            if (review == null)
                return Json(new { success = false, message = "Review not found." });

            int chaletId = review.ChaletId;
            _unitOfWork.ChaletReview.Remove(review);
            _unitOfWork.Save();
            _reviewService.InvalidateCache(chaletId);
            _reviewService.RefreshSummary(chaletId);

            return Json(new { success = true, message = "Review deleted." });
        }

        #endregion
    }
}
