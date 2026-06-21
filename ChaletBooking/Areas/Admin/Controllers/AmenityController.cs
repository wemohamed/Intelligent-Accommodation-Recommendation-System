using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.ViewModels;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator)]
    public class AmenityController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditLogService _auditLog;

        public AmenityController(IUnitOfWork unitOfWork, IAuditLogService auditLog)
        {
            _unitOfWork = unitOfWork;
            _auditLog = auditLog;
        }

        public IActionResult Index()
        {
            List<Amenity> amenities = _unitOfWork.Amenity.GetAll().ToList();
            return View(amenities);
        }

        public IActionResult Upsert(int? id)
        {
            AmenityVM amenityVM = new() { Amenity = new Amenity() };
            if (id != null && id != 0)
                amenityVM.Amenity = _unitOfWork.Amenity.Get(u => u.Id == id);
            return View(amenityVM);
        }

        [HttpPost]
        public IActionResult Upsert(AmenityVM amenityVM)
        {
            if (ModelState.IsValid)
            {
                bool isNew = amenityVM.Amenity.Id == 0;
                if (isNew)
                    _unitOfWork.Amenity.Add(amenityVM.Amenity);
                else
                    _unitOfWork.Amenity.Update(amenityVM.Amenity);

                _unitOfWork.Save();
                _auditLog.Log("Amenity", amenityVM.Amenity.Id, isNew ? "Created" : "Updated",
                    $"Amenity '{amenityVM.Amenity.Name}' {(isNew ? "created" : "updated")}");
                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar")
                    ? "تم حفظ المرفق بنجاح."
                    : "Amenity has been saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(amenityVM);
        }

        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Amenity> objAmenityList = _unitOfWork.Amenity.GetAll().ToList();
            return Json(new { data = objAmenityList });
        }

        [HttpDelete]
        public IActionResult Delete(int? Id)
        {
            var amenityToDelete = _unitOfWork.Amenity.Get(u => u.Id == Id);
            if (amenityToDelete == null)
                return Json(new { success = false, message = "Error while deleting" });

            _unitOfWork.Amenity.Remove(amenityToDelete);
            _unitOfWork.Save();
            _auditLog.Log("Amenity", Id.Value, "Deleted", $"Amenity '{amenityToDelete.Name}' deleted");
            return Json(new { success = true, message = "Delete successful" });
        }
        #endregion
    }
}
