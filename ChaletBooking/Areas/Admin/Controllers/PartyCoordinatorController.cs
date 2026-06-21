using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using ChaletBooking.Core.Utilities;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator)]
    public class PartyCoordinatorController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PartyCoordinatorController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }

        /// <summary>
        /// Displays the details of the party coordinator. If none exists, shows a not found message.
        /// </summary>**
        public IActionResult Details()
        {
            var coordinator = _unitOfWork.PartyCoordinator.GetAll().FirstOrDefault();
            if (coordinator == null)
            {
                return NotFound("No party coordinator found. Please create one.");
            }
            return View(coordinator);
        }

        /// <summary>
        /// Handles the GET request for creating or editing the party coordinator.
        /// Retrieves the existing coordinator if one exists; otherwise, provides a new instance.
        /// </summary>**
        public IActionResult Upsert()
        {
            var coordinator = _unitOfWork.PartyCoordinator.GetAll().FirstOrDefault();
            if (coordinator == null)
            {
                coordinator = new PartyCoordinator();
            }
            return View(coordinator);
        }

        /// <summary>
        /// Handles the POST request to create or update the party coordinator,
        /// including processing services and image uploads.
        /// </summary>**
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(PartyCoordinator coordinator, List<IFormFile> images)
        {
            if (ModelState.IsValid)
            {
                // Handle services input from the form as a comma-separated string
                string servicesInput = Request.Form["ServicesInput"];
                coordinator.Services = servicesInput.Split(',')
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToList();

                string servicesArInput = Request.Form["ServicesArInput"];
                coordinator.ServicesAr = servicesArInput.Split(',')
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToList();

                string wwwrootPath = _webHostEnvironment.WebRootPath;
                var existingCoordinator = _unitOfWork.PartyCoordinator.Get(u => u.Id == coordinator.Id);

                // Handle image uploads
                if (images != null && images.Any())
                {
                    string imagePath = Path.Combine(wwwrootPath, "images", "coordinatorImages");
                    if (!Directory.Exists(imagePath)) Directory.CreateDirectory(imagePath);

                    // Delete old images if updating
                    if (existingCoordinator?.ImageUrls != null)
                    {
                        foreach (var oldImageUrl in existingCoordinator.ImageUrls)
                        {
                            var oldImagePath = Path.Combine(wwwrootPath, oldImageUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldImagePath)) System.IO.File.Delete(oldImagePath);
                        }
                    }

                    coordinator.ImageUrls = new List<string>();
                    foreach (var image in images)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                        using (var fileStream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create))
                        {
                            image.CopyTo(fileStream);
                        }
                        coordinator.ImageUrls.Add($"/images/coordinatorImages/{fileName}");
                    }
                }
                else if (existingCoordinator != null)
                {
                    // Retain existing images if no new ones are uploaded
                    coordinator.ImageUrls = existingCoordinator.ImageUrls;
                }

                // Save to database
                if (coordinator.Id == 0)
                {
                    _unitOfWork.PartyCoordinator.Add(coordinator);
                }
                else
                {
                    _unitOfWork.PartyCoordinator.Update(coordinator);
                }
                _unitOfWork.Save();

                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم حفظ منسق الحفلات بنجاح." : "Party coordinator has been saved successfully.";
                return RedirectToAction(nameof(Details));
            }

            // If model state is invalid, return to the form with the current data
            return View(coordinator);
        }
    }
}