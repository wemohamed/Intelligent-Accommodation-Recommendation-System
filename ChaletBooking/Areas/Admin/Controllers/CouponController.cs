using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_Marketer)]
    public class CouponController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CouponController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Upsert(int? id)
        {
            CouponVM couponVM = new()
            {
                CouponTypeList = GetCouponTypesSelectList(),
                Coupon = new Coupon()
                {
                    IsActive = true // Default to active for new coupons
                }
            };

            if (id == null || id == 0)
            {
                return View(couponVM);
            }
            else
            {
                couponVM.Coupon = _unitOfWork.Coupon.Get(u => u.Id == id);
                if (couponVM.Coupon == null)
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "لم يتم العثور على القسيمة." : "Coupon not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(couponVM);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(CouponVM couponVM)
        {
            if (couponVM.Coupon.Type == CouponType.Percentage && couponVM.Coupon.Value > 100)
            {
                ModelState.AddModelError("Coupon.Value", "Percentage value cannot exceed 100.");
            }

            var existingCoupon = _unitOfWork.Coupon.Get(c => c.Code.ToUpper() == couponVM.Coupon.Code.ToUpper());
            if (existingCoupon != null && existingCoupon.Id != couponVM.Coupon.Id)
            {
                ModelState.AddModelError("Coupon.Code", "Coupon code must be unique.");
            }


            if (ModelState.IsValid)
            {
                // Ensure Code is uppercase before saving
                if (!string.IsNullOrEmpty(couponVM.Coupon.Code))
                {
                    couponVM.Coupon.Code = couponVM.Coupon.Code.ToUpper();
                }

                string successMessage;
                if (couponVM.Coupon.Id == 0)
                {
                    // Create
                    _unitOfWork.Coupon.Add(couponVM.Coupon);
                    successMessage = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إنشاء القسيمة بنجاح." : "Coupon created successfully.";
                }
                else
                {
                    // Update
                    _unitOfWork.Coupon.Update(couponVM.Coupon);
                    successMessage = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث القسيمة بنجاح." : "Coupon updated successfully.";
                }

                _unitOfWork.Save();
                TempData["success"] = successMessage;
                return RedirectToAction(nameof(Index));
            }

            couponVM.CouponTypeList = GetCouponTypesSelectList();
            return View(couponVM);
        }

        // Helper method to populate CouponType SelectList
        private IEnumerable<SelectListItem> GetCouponTypesSelectList()
        {
            return Enum.GetValues(typeof(CouponType)).Cast<CouponType>()
                       .Select(e => new SelectListItem
                       {
                           Value = ((int)e).ToString(),
                           Text = e.ToString()
                       });
        }


        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Coupon> couponList = _unitOfWork.Coupon.GetAll().ToList();
            return Json(new { data = couponList });
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var couponToDelete = _unitOfWork.Coupon.Get(u => u.Id == id);
            if (couponToDelete == null)
            {
                return Json(new { success = false, message = "Error: Coupon not found." });
            }

            _unitOfWork.Coupon.Remove(couponToDelete);
            _unitOfWork.Save();

            return Json(new { success = true, message = "Coupon deleted successfully." });
        }
        #endregion
    }
}