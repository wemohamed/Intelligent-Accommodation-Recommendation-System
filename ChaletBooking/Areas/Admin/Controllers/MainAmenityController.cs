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
    public class MainAmenityController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditLogService _auditLog;

        public MainAmenityController(IUnitOfWork unitOfWork, IAuditLogService auditLog)
        {
            _unitOfWork = unitOfWork;
            _auditLog = auditLog;
        }

        public IActionResult Index()
        {
            List<MainAmenity> mainAmenities = _unitOfWork.MainAmenity.GetAll().ToList();
            return View(mainAmenities);
        }

        public IActionResult Upsert(int? id)
        {
            MainAmenityVM vm = new() { MainAmenity = new MainAmenity() };
            if (id != null && id != 0)
                vm.MainAmenity = _unitOfWork.MainAmenity.Get(u => u.Id == id);
            return View(vm);
        }

        [HttpPost]
        public IActionResult Upsert(MainAmenityVM vm)
        {
            if (ModelState.IsValid)
            {
                bool isNew = vm.MainAmenity.Id == 0;
                if (isNew)
                    _unitOfWork.MainAmenity.Add(vm.MainAmenity);
                else
                    _unitOfWork.MainAmenity.Update(vm.MainAmenity);

                _unitOfWork.Save();
                _auditLog.Log("MainAmenity", vm.MainAmenity.Id, isNew ? "Created" : "Updated",
                    $"Main amenity '{vm.MainAmenity.Name}' {(isNew ? "created" : "updated")}");
                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar")
                    ? "تم حفظ المرفق بنجاح."
                    : "Amenity has been saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            List<MainAmenity> objMainAmenityList = _unitOfWork.MainAmenity.GetAll().ToList();
            return Json(new { data = objMainAmenityList });
        }

        [HttpDelete]
        public IActionResult Delete(int? Id)
        {
            var mainAmenityToDelete = _unitOfWork.MainAmenity.Get(u => u.Id == Id);
            if (mainAmenityToDelete == null)
                return Json(new { success = false, message = "Error while deleting" });

            _unitOfWork.MainAmenity.Remove(mainAmenityToDelete);
            _unitOfWork.Save();
            _auditLog.Log("MainAmenity", Id.Value, "Deleted", $"Main amenity '{mainAmenityToDelete.Name}' deleted");
            return Json(new { success = true, message = "Delete successful" });
        }
        #endregion
    }
}
