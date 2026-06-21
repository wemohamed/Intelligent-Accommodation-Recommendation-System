using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Web.ViewModels;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChaletMealConfigController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ChaletMealConfigController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var chaletMealConfigs = _unitOfWork.ChaletMealConfig.GetAll(tracked: false,includeProperties: "Chalet,MealType");
            return View(chaletMealConfigs);
        }

        public IActionResult Upsert(int? id, int? chaletId)
        {
            ChaletMealConfigVM chaletMealConfigVM = new()
            {
                ChaletMealConfig = new ChaletMealConfig(),
                ChaletList = _unitOfWork.Chalet.GetAll().Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }),
                MealTypeList = _unitOfWork.MealType.GetAll().Select(m => new SelectListItem
                {
                    Text = m.ServingSize.HasValue ? $"{m.Name} ({m.ServingSize} guests)" : m.Name,
                    Value = m.Id.ToString()
                })
            };

            if (id == null || id == 0)
            {
                // Create
                if (chaletId.HasValue)
                {
                    chaletMealConfigVM.ChaletMealConfig.ChaletId = chaletId.Value;
                }
                return View(chaletMealConfigVM);
            }
            else
            {
                // Update
                chaletMealConfigVM.ChaletMealConfig = _unitOfWork.ChaletMealConfig.Get(u => u.Id == id);
                if (chaletMealConfigVM.ChaletMealConfig == null)
                {
                    return NotFound();
                }
                return View(chaletMealConfigVM);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ChaletMealConfigVM chaletMealConfigVM)
        {
            if (ModelState.IsValid)
            {
                if (chaletMealConfigVM.ChaletMealConfig.Id == 0)
                {
                    // Create
                    _unitOfWork.ChaletMealConfig.Add(chaletMealConfigVM.ChaletMealConfig);
                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إنشاء إعداد وجبات الشاليه بنجاح" : "Chalet Meal Configuration created successfully";
                }
                else
                {
                    // Update
                    _unitOfWork.ChaletMealConfig.Update(chaletMealConfigVM.ChaletMealConfig);
                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث إعداد وجبات الشاليه بنجاح" : "Chalet Meal Configuration updated successfully";
                }
                _unitOfWork.Save();
                return RedirectToAction("Index");
            }
            else
            {
                chaletMealConfigVM.ChaletList = _unitOfWork.Chalet.GetAll().Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                });
                chaletMealConfigVM.MealTypeList = _unitOfWork.MealType.GetAll().Select(m => new SelectListItem
                {
                    Text = m.ServingSize.HasValue ? $"{m.Name} ({m.ServingSize} guests)" : m.Name,
                    Value = m.Id.ToString()
                });
            }

            TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "خطأ، يرجى المحاولة مرة أخرى" : "Error, please try again";
            return View(chaletMealConfigVM);
        }

        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            var chaletMealConfigList = _unitOfWork.ChaletMealConfig.GetAll(tracked: false,includeProperties: "Chalet,MealType");
            return Json(new { data = chaletMealConfigList });
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var obj = _unitOfWork.ChaletMealConfig.Get(u => u.Id == id);
            if (obj == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.ChaletMealConfig.Remove(obj);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Delete Successful" });
        }
        #endregion
    }
}