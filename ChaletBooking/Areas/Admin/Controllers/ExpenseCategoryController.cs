using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using System.Globalization;
using System.Linq;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_BookingCoordinator + "," + SD.Role_Marketer)]
    public class ExpenseCategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExpenseCategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<ExpenseCategory> expenseCategories = _unitOfWork.ExpenseCategory.GetAll().ToList();
            return View(expenseCategories);
        }

        // GET: Admin/ExpenseCategory/Upsert
        public IActionResult Upsert(int? id)
        {
            ExpenseCategory expenseCategory = new();
            if (id == null || id == 0)
            {
                // Create mode: return an empty category model
                return View(expenseCategory);
            }
            else
            {
                // Edit mode: fetch the category by id
                expenseCategory = _unitOfWork.ExpenseCategory.Get(u => u.Id == id);
                if (expenseCategory == null)
                {
                    return NotFound();
                }
                return View(expenseCategory);
            }
        }

        // POST: Admin/ExpenseCategory/Upsert
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ExpenseCategory expenseCategory)
        {
            if (ModelState.IsValid)
            {
                if (expenseCategory.Id == 0)
                {
                    // Create new expense category
                    _unitOfWork.ExpenseCategory.Add(expenseCategory);
                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إنشاء فئة المصروف بنجاح." : "Expense category has been created successfully.";
                }
                else
                {
                    // Update existing expense category
                    _unitOfWork.ExpenseCategory.Update(expenseCategory);
                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث فئة المصروف بنجاح." : "Expense category has been updated successfully.";
                }
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            // If model state is invalid, return to the view with the current model to display validation errors.
            return View(expenseCategory);
        }

        #region API CALLS
        [HttpGet] // to use dataTables in the view
        public IActionResult GetAll()
        {
            List<ExpenseCategory> categoryList = _unitOfWork.ExpenseCategory.GetAll().ToList();
            return Json(new { data = categoryList });
        }

        [HttpDelete] // to delete a record with sweet alert
        public IActionResult Delete(int? Id)
        {
            var categoryToBeDeleted = _unitOfWork.ExpenseCategory.Get(u => u.Id == Id);
            if (categoryToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            _unitOfWork.ExpenseCategory.Remove(categoryToBeDeleted);
            _unitOfWork.Save();

            return Json(new { success = true, message = "Delete successful" });
        }
        #endregion
    }
}
