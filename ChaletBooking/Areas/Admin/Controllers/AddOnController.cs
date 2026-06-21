using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator)]
    public class AddOnController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AddOnController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            List<AddOn> addOns = _unitOfWork.AddOn.GetAll().ToList();
            return View(addOns);
        }

        public IActionResult Upsert(int? id)
        {
            if (id == null || id == 0)
            {
                return View(new AddOn());
            }
            else
            {
                AddOn? obj = _unitOfWork.AddOn.Get(u => u.Id == id);
                if (obj == null)
                {
                    return NotFound();
                }
                return View(obj);
            }
        }

        [HttpPost]
        public IActionResult Upsert(AddOn addOn, IFormFile? addOnImage)
        {
            if (ModelState.IsValid)
            {
                string wwwrootPath = _webHostEnvironment.WebRootPath;
                var existingAddOn = _unitOfWork.AddOn.Get(u => u.Id == addOn.Id);

                if (addOnImage != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(addOnImage.FileName);
                    string imagePath = Path.Combine(wwwrootPath, "images", "addOnImages");

                    if (!Directory.Exists(imagePath)) Directory.CreateDirectory(imagePath);

                    if (existingAddOn != null && !string.IsNullOrEmpty(existingAddOn.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(wwwrootPath, existingAddOn.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath)) System.IO.File.Delete(oldImagePath);
                    }

                    using (var fileStream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create))
                    {
                        addOnImage.CopyTo(fileStream);
                    }
                    addOn.ImageUrl = $"/images/addOnImages/{fileName}";
                }
                else if (existingAddOn != null)
                {
                    addOn.ImageUrl = existingAddOn.ImageUrl;
                }

                if (addOn.Id == 0)
                {
                    addOn.CreatedDate = DateTime.UtcNow;
                    _unitOfWork.AddOn.Add(addOn);
                }
                else
                {
                    addOn.UpdatedDate = DateTime.UtcNow;
                    _unitOfWork.AddOn.Update(addOn);
                }

                _unitOfWork.Save();
                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم حفظ الإضافة بنجاح." : "Add-On has been saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(addOn);
        }

        #region API CALLS

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var addOnToBeDeleted = _unitOfWork.AddOn.Get(u => u.Id == id);
            if (addOnToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            // Delete main image
            string wwwrootPath = _webHostEnvironment.WebRootPath;
            if (!string.IsNullOrEmpty(addOnToBeDeleted.ImageUrl))
            {
                var oldImagePath = Path.Combine(wwwrootPath, addOnToBeDeleted.ImageUrl.TrimStart('/'));
                try
                {
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = $"Error deleting image: {ex.Message}" });
                }
            }

            try
            {
                _unitOfWork.AddOn.Remove(addOnToBeDeleted);
                _unitOfWork.Save();
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error deleting add-on: {ex.Message}" });
            }

            return Json(new { success = true, message = "Deleted successfully" });
        }

        #endregion
    }
}