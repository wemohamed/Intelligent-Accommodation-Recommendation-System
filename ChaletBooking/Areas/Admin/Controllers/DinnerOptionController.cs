using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using System.Runtime.InteropServices;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator)]
    public class DinnerOptionController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public DinnerOptionController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<DinnerOption> dinnerOption = _unitOfWork.DinnerOption.GetAll().ToList();
            return View(dinnerOption);
        }

        public IActionResult Upsert(int? id)
        {
            if (id == null || id == 0)
            {
                return View(new DinnerOption());
            }
            else
            {
                DinnerOption? obj = _unitOfWork.DinnerOption.Get(u => u.Id == id);
                if (obj == null)
                {
                    return NotFound();
                }
                return View(obj);
            }
        }

        [HttpPost]
        public IActionResult Upsert(DinnerOption dinnerOption, IFormFile? dinnerImage)
        {
            if (ModelState.IsValid)
            {
                string wwwrootPath = _webHostEnvironment.WebRootPath;
                var existingDinnerOption = _unitOfWork.DinnerOption.Get(u => u.Id == dinnerOption.Id);

                if (dinnerImage != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(dinnerImage.FileName);
                    string imagePath = Path.Combine(wwwrootPath, "images", "dinnerImages");

                    if (!Directory.Exists(imagePath)) Directory.CreateDirectory(imagePath);

                    if (existingDinnerOption != null && !string.IsNullOrEmpty(existingDinnerOption.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(wwwrootPath, existingDinnerOption.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath)) System.IO.File.Delete(oldImagePath);
                    }

                    using (var fileStream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create))
                    {
                        dinnerImage.CopyTo(fileStream);
                    }
                    dinnerOption.ImageUrl = $"/images/dinnerImages/{fileName}";
                }
                else if (existingDinnerOption != null)
                {
                    dinnerOption.ImageUrl = existingDinnerOption.ImageUrl;
                }



                if (dinnerOption.Id == 0)
                {
                    _unitOfWork.DinnerOption.Add(dinnerOption);
                }
                else
                {
                    _unitOfWork.DinnerOption.Update(dinnerOption);
                }
                _unitOfWork.Save();
                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم حفظ خيار العشاء بنجاح." : "Dinner Option has been saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(dinnerOption);
        }

        #region API CALL
        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var dinnerOptionToBeDeleted = _unitOfWork.DinnerOption.Get(u => u.Id == id);
            if (dinnerOptionToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            // Delete main image
            string wwwrootPath = _webHostEnvironment.WebRootPath;
            if (!string.IsNullOrEmpty(dinnerOptionToBeDeleted.ImageUrl))
            {
                var oldImagePath = Path.Combine(wwwrootPath, dinnerOptionToBeDeleted.ImageUrl.TrimStart('/'));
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
            try
            {
                _unitOfWork.DinnerOption.Remove(dinnerOptionToBeDeleted);
                _unitOfWork.Save();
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