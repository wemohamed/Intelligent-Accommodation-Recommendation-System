using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using X.PagedList.Extensions;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator)]
    public class MealTypeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MealTypeController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<MealType> mealTypes = _unitOfWork.MealType.GetAll(u=>!u.IsDeleted).ToList();
            return View(mealTypes);
        }

        public IActionResult DeletedMeals(int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 10;

            var deletedMeals = _unitOfWork.MealType
                .GetAll(m => m.IsDeleted)
                .OrderBy(m => m.Name)
                .ToPagedList(pageNumber, pageSize);

            return View(deletedMeals);
        }

        public IActionResult Upsert(int? id)
        {
            if (id == null || id == 0)
            {
                return View(new MealType());
            }
            else
            {
                MealType? obj = _unitOfWork.MealType.Get(u => u.Id == id);
                if (obj == null)
                {
                    return NotFound();
                }
                return View(obj);
            }
        }

        [HttpPost]
        public IActionResult Upsert(MealType mealType, IFormFile? mealImage)
        {
            if (ModelState.IsValid)
            {
                string wwwrootPath = _webHostEnvironment.WebRootPath;
                var existingMealType = _unitOfWork.MealType.Get(u => u.Id == mealType.Id);

                if (mealImage != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(mealImage.FileName);
                    string imagePath = Path.Combine(wwwrootPath, "images", "mealImages");

                    if (!Directory.Exists(imagePath)) Directory.CreateDirectory(imagePath);

                    if (existingMealType != null && !string.IsNullOrEmpty(existingMealType.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(wwwrootPath, existingMealType.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath)) System.IO.File.Delete(oldImagePath);
                    }

                    using (var fileStream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create))
                    {
                        mealImage.CopyTo(fileStream);
                    }
                    mealType.ImageUrl = $"/images/mealImages/{fileName}";
                }
                else if (existingMealType != null)
                {
                    mealType.ImageUrl = existingMealType.ImageUrl;
                }

                if (mealType.Id == 0)
                {
                    mealType.CreatedDate = DateTime.UtcNow;
                    _unitOfWork.MealType.Add(mealType);
                }
                else
                {
                    mealType.UpdatedDate = DateTime.UtcNow;
                    _unitOfWork.MealType.Update(mealType);
                }

                _unitOfWork.Save();
                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم حفظ نوع الوجبة بنجاح." : "Meal Type has been saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(mealType);
        }

        #region API CALLS

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var mealType = _unitOfWork.MealType.Get(u => u.Id == id);
            if (mealType == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            try
            {
                // Soft delete
                mealType.IsActive = false;
                mealType.IsDeleted = true;
                mealType.UpdatedDate = DateTime.UtcNow;

                _unitOfWork.MealType.Update(mealType);
                _unitOfWork.Save();
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error deleting meal type: {ex.Message}" });
            }

            return Json(new { success = true, message = "Meal type archived successfully" });
        }

        [HttpPost]
        public IActionResult Restore(int id)
        {
            var mealType = _unitOfWork.MealType.Get(u => u.Id == id);
            if (mealType == null)
            {
                return Json(new { success = false, message = "Meal type not found" });
            }

            try
            {
                mealType.IsActive = true;
                mealType.IsDeleted = false;
                mealType.UpdatedDate = DateTime.UtcNow;

                _unitOfWork.MealType.Update(mealType);
                _unitOfWork.Save();
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error restoring meal type: {ex.Message}" });
            }

            return Json(new { success = true, message = "Meal type restored successfully" });
        }

        #endregion
    }
}