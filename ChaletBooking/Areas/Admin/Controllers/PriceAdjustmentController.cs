using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.ViewModels;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_BookingCoordinator + "," + SD.Role_Marketer)]
    public class PriceAdjustmentController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public PriceAdjustmentController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: /Admin/PriceAdjustment/Index
        public IActionResult Index(int chaletId)
        {
            var list = _unitOfWork.PriceAdjustment
                 .GetAll(includeProperties: "Chalet")
                 .ToList();

            return View(list);
        }

        // GET: /Admin/PriceAdjustment/Upsert?chaletId=5&id=3
        public IActionResult Upsert(int chaletId, int? id)
        {
            var vm = new PriceAdjustmentVM
            {
                ChaletList = _unitOfWork.Chalet.GetAll()
                    .Select(c => new SelectListItem
                    {
                        Text = c.Name,
                        Value = c.Id.ToString()
                    }),
                PriceAdjustment = id.HasValue
                    ? _unitOfWork.PriceAdjustment.Get(pa => pa.Id == id.Value)
                    : new PriceAdjustment { ChaletId = chaletId }
            };
            return View(vm);
        }

        // POST: /Admin/PriceAdjustment/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(PriceAdjustmentVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.ChaletList = _unitOfWork.Chalet.GetAll()
                    .Select(c => new SelectListItem
                    {
                        Text = c.Name,
                        Value = c.Id.ToString()
                    });
                return View(vm);
            }

            if (vm.PriceAdjustment.Id == 0)
                _unitOfWork.PriceAdjustment.Add(vm.PriceAdjustment);
            else
                _unitOfWork.PriceAdjustment.Update(vm.PriceAdjustment);

            _unitOfWork.Save();
            TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم حفظ تعديل الأسعار." : "Pricing adjustment saved.";
            return RedirectToAction(nameof(Index), new { chaletId = vm.PriceAdjustment.ChaletId });
        }

        // DELETE: /Admin/PriceAdjustment/Delete/3
        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return Json(new { success = false, message = "Invalid ID" });

            var adj = _unitOfWork.PriceAdjustment.Get(pa => pa.Id == id.Value);
            if (adj == null)
                return Json(new { success = false, message = "Not found" });

            _unitOfWork.PriceAdjustment.Remove(adj);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Deleted" });
        }
    }
}
