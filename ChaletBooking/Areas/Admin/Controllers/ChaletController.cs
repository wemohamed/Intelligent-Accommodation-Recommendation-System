using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ChaletController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IAuditLogService _auditLog;
        public ChaletController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, IAuditLogService auditLog)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _auditLog = auditLog;
        }

        public IActionResult Index()
        {
            List<Chalet> chalets = _unitOfWork.Chalet.GetAll().ToList();
            return View(chalets);
        }

        [Authorize(Roles = SD.Role_Administrator)]
        public IActionResult Upsert(int? id)
        {
            ViewBag.AllAmenities = _unitOfWork.Amenity.GetAll().OrderBy(a => a.Name).ToList();
            ViewBag.AllMainAmenities = _unitOfWork.MainAmenity.GetAll().OrderBy(m => m.Name).ToList();

            if (id == null || id == 0)
            {
                ViewBag.SelectedAmenityIds = new HashSet<int>();
                ViewBag.SelectedMainAmenityIds = new HashSet<int>();
                return View(new Chalet());
            }
            else
            {
                Chalet? obj = _unitOfWork.Chalet.Get(u => u.Id == id);
                if (obj == null) return NotFound();

                ViewBag.SelectedAmenityIds = _unitOfWork.ChaletAmenity
                    .GetAll(ca => ca.ChaletId == id).Select(ca => ca.AmenityId).ToHashSet();
                ViewBag.SelectedMainAmenityIds = _unitOfWork.ChaletMainAmenity
                    .GetAll(cma => cma.ChaletId == id).Select(cma => cma.MainAmenityId).ToHashSet();

                return View(obj);
            }
        }
        [Authorize(Roles = SD.Role_Administrator)]
        [HttpPost]
        public IActionResult Upsert(Chalet chalet, IFormFile? mainImage, List<IFormFile>? additionalImages, IFormFile? video,
            [FromForm] int[] selectedAmenityIds, [FromForm] int[] selectedMainAmenityIds)
        {
            // At least one booking mode must be selected
            if (!chalet.SupportsFullDay && !chalet.SupportsEveningSlot)
                ModelState.AddModelError("", "At least one booking mode must be enabled.");

            // Evening slot fields are required when enabled
            if (chalet.SupportsEveningSlot)
            {
                if (chalet.EveningSlotStart == null)
                    ModelState.AddModelError(nameof(chalet.EveningSlotStart), "Evening slot start time is required.");
                if (chalet.EveningSlotEnd == null)
                    ModelState.AddModelError(nameof(chalet.EveningSlotEnd), "Evening slot end time is required.");
                else if (chalet.EveningSlotStart != null && chalet.EveningSlotEnd <= chalet.EveningSlotStart)
                    ModelState.AddModelError(nameof(chalet.EveningSlotEnd), "Slot end time must be after start time.");
                if (chalet.EveningSlotWeekdayPrice == null || chalet.EveningSlotWeekdayPrice <= 0)
                    ModelState.AddModelError(nameof(chalet.EveningSlotWeekdayPrice), "Evening weekday price is required.");
                if (chalet.EveningSlotWeekendPrice == null || chalet.EveningSlotWeekendPrice <= 0)
                    ModelState.AddModelError(nameof(chalet.EveningSlotWeekendPrice), "Evening weekend price is required.");
            }

            if (ModelState.IsValid)
            {
                string wwwrootPath = _webHostEnvironment.WebRootPath;
                var existingChalet = _unitOfWork.Chalet.Get(u => u.Id == chalet.Id);

                // Handle main image
                if (mainImage != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(mainImage.FileName);
                    string imagePath = Path.Combine(wwwrootPath, "images", "chaletImages");

                    if (!Directory.Exists(imagePath)) Directory.CreateDirectory(imagePath);

                    if (existingChalet != null && !string.IsNullOrEmpty(existingChalet.MainImageUrl))
                    {
                        var oldImagePath = Path.Combine(wwwrootPath, existingChalet.MainImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath)) System.IO.File.Delete(oldImagePath);
                    }

                    using (var fileStream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create))
                    {
                        mainImage.CopyTo(fileStream);
                    }
                    chalet.MainImageUrl = $"/images/chaletImages/{fileName}";
                }
                else if (existingChalet != null)
                {
                    chalet.MainImageUrl = existingChalet.MainImageUrl;
                }

                // Handle additional images
                if (additionalImages != null && additionalImages.Any())
                {
                    string imagePath = Path.Combine(wwwrootPath, "images", "chaletImages");
                    if (!Directory.Exists(imagePath)) Directory.CreateDirectory(imagePath);

                    if (existingChalet?.AdditionalImageUrls != null)
                    {
                        foreach (var oldImageUrl in existingChalet.AdditionalImageUrls)
                        {
                            var oldImagePath = Path.Combine(wwwrootPath, oldImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldImagePath)) System.IO.File.Delete(oldImagePath);
                        }
                    }

                    chalet.AdditionalImageUrls = new List<string>();
                    foreach (var image in additionalImages)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                        using (var fileStream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create))
                        {
                            image.CopyTo(fileStream);
                        }
                        chalet.AdditionalImageUrls.Add($"/images/chaletImages/{fileName}");
                    }
                }
                else if (existingChalet != null)
                {
                    chalet.AdditionalImageUrls = existingChalet.AdditionalImageUrls;
                }

                // Handle video
                if (video != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(video.FileName);
                    string videoPath = Path.Combine(wwwrootPath, "videos", "chaletVideos");

                    if (!Directory.Exists(videoPath)) Directory.CreateDirectory(videoPath);

                    if (existingChalet != null && !string.IsNullOrEmpty(existingChalet.VideoUrl))
                    {
                        var oldVideoPath = Path.Combine(wwwrootPath, existingChalet.VideoUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldVideoPath)) System.IO.File.Delete(oldVideoPath);
                    }

                    using (var fileStream = new FileStream(Path.Combine(videoPath, fileName), FileMode.Create))
                    {
                        video.CopyTo(fileStream);
                    }
                    chalet.VideoUrl = $"/videos/chaletVideos/{fileName}";
                }
                else if (existingChalet != null)
                {
                    chalet.VideoUrl = existingChalet.VideoUrl;
                }

                bool isNew = chalet.Id == 0;
                if (isNew)
                {
                    _unitOfWork.Chalet.Add(chalet);
                    _unitOfWork.Save();
                }
                else
                {
                    _unitOfWork.Chalet.Update(chalet);
                    _unitOfWork.Save();
                }

                // Sync ChaletAmenity join table
                var existingAmenityLinks = _unitOfWork.ChaletAmenity.GetAll(ca => ca.ChaletId == chalet.Id).ToList();
                foreach (var link in existingAmenityLinks)
                    _unitOfWork.ChaletAmenity.Remove(link);
                foreach (var amenityId in selectedAmenityIds)
                    _unitOfWork.ChaletAmenity.Add(new ChaletAmenity { ChaletId = chalet.Id, AmenityId = amenityId });

                // Sync ChaletMainAmenity join table
                var existingMainAmenityLinks = _unitOfWork.ChaletMainAmenity.GetAll(cma => cma.ChaletId == chalet.Id).ToList();
                foreach (var link in existingMainAmenityLinks)
                    _unitOfWork.ChaletMainAmenity.Remove(link);
                foreach (var mainAmenityId in selectedMainAmenityIds)
                    _unitOfWork.ChaletMainAmenity.Add(new ChaletMainAmenity { ChaletId = chalet.Id, MainAmenityId = mainAmenityId });

                _unitOfWork.Save();

                _auditLog.Log("Chalet", chalet.Id, isNew ? "Created" : "Updated",
                    $"Chalet '{chalet.Name}' {(isNew ? "created" : "updated")}");

                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم حفظ الشاليه بنجاح." : "Chalet has been saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.AllAmenities = _unitOfWork.Amenity.GetAll().OrderBy(a => a.Name).ToList();
            ViewBag.AllMainAmenities = _unitOfWork.MainAmenity.GetAll().OrderBy(m => m.Name).ToList();
            ViewBag.SelectedAmenityIds = selectedAmenityIds.ToHashSet();
            ViewBag.SelectedMainAmenityIds = selectedMainAmenityIds.ToHashSet();
            return View(chalet);
        }

        #region API CALLS
        [HttpGet]
        public IActionResult GetChalets()
        {
            List<Chalet> objChaletList = _unitOfWork.Chalet.GetAll().ToList();
            return Json(new { data = objChaletList });
        }
        [Authorize(Roles = SD.Role_Administrator)]
        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            // Check if ID is null
            if (id == null)
            {
                return Json(new { success = false, message = "Invalid ID" });
            }

            // Retrieve the chalet to be deleted
            var chaletToBeDeleted = _unitOfWork.Chalet.Get(u => u.Id == id);
            if (chaletToBeDeleted == null)
            {
                return Json(new { success = false, message = "Chalet not found" });
            }

            string wwwrootPath = _webHostEnvironment.WebRootPath;

            // Delete main image
            if (!string.IsNullOrEmpty(chaletToBeDeleted.MainImageUrl))
            {
                var oldImagePath = Path.Combine(wwwrootPath, chaletToBeDeleted.MainImageUrl.TrimStart('/'));
                try
                {
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = $"Error deleting main image: {ex.Message}" });
                }
            }

            // Delete additional images
            if (chaletToBeDeleted.AdditionalImageUrls != null)
            {
                foreach (var imageUrl in chaletToBeDeleted.AdditionalImageUrls)
                {
                    var imagePath = Path.Combine(wwwrootPath, imageUrl.TrimStart('/'));
                    try
                    {
                        if (System.IO.File.Exists(imagePath))
                        {
                            System.IO.File.Delete(imagePath);
                        }
                    }
                    catch (Exception ex)
                    {
                        return Json(new { success = false, message = $"Error deleting additional image: {ex.Message}" });
                    }
                }
            }

            // Delete main video
            if (!string.IsNullOrEmpty(chaletToBeDeleted.VideoUrl))
            {
                var oldVideoPath = Path.Combine(wwwrootPath, chaletToBeDeleted.VideoUrl.TrimStart('/'));
                try
                {
                    if (System.IO.File.Exists(oldVideoPath))
                    {
                        System.IO.File.Delete(oldVideoPath);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = $"Error deleting video: {ex.Message}" });
                }
            }

            // Delete the chalet from the database
            try
            {
                int chaletId = chaletToBeDeleted.Id;
                string chaletName = chaletToBeDeleted.Name;
                _unitOfWork.Chalet.Remove(chaletToBeDeleted);
                _unitOfWork.Save();
                _auditLog.Log("Chalet", chaletId, "Deleted", $"Chalet '{chaletName}' deleted");
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error deleting chalet: {ex.Message}" });
            }

            return Json(new { success = true, message = "Deleted successfully" });
        }
        #endregion
    }
}
