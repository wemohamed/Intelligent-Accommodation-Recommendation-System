using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.PixelFormats;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.Services.Interface;
using ChaletBooking.Web.ViewModels;
namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_BookingCoordinator + "," + SD.Role_Marketer)]
    public class ExpenseController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IReportExportService _reportService;
        private readonly bool isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";

        public ExpenseController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment, IReportExportService reportService)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _reportService = reportService;
        }

        public IActionResult Index()
        {
            var expenseVM = new ExpenseVM()
            {
                Expense = new Expense(),
                CategoryList = _unitOfWork.ExpenseCategory.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                }),
                ChaletList = _unitOfWork.Chalet.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                }),
                PaymentMethodList = GetPaymentMethodList()
            };
            return View(expenseVM);
        }

        public IActionResult Upsert(int? id)
        {
            ExpenseVM expenseVM = new()
            {
                Expense = new Expense(),
                CategoryList = _unitOfWork.ExpenseCategory.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                }),
                ChaletList = _unitOfWork.Chalet.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                }),
                PaymentMethodList = GetPaymentMethodList()
            };

            if (id == null || id == 0)
            {
                // Create mode
                expenseVM.Expense.Date = DateTime.Now; // Set default date to today
                return View(expenseVM);
            }
            else
            {
                // Edit mode
                expenseVM.Expense = _unitOfWork.Expense.Get(u => u.Id == id, includeProperties: "Chalet,Category");
                if (expenseVM.Expense == null)
                {
                    return NotFound();
                }
                return View(expenseVM);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ExpenseVM expenseVM, IFormFile? receiptImage)
        {
            if (ModelState.IsValid)
            {
                string wwwrootPath = _webHostEnvironment.WebRootPath;
                var existingExpense = _unitOfWork.Expense.Get(u => u.Id == expenseVM.Expense.Id);

                if (expenseVM.Expense.Id == 0)
                {
                    expenseVM.Expense.AddedBy = User.Identity?.Name?.Split('@')[0] ?? "Unknown User";
                }

                if (receiptImage != null)
                {
                    string fileExtension = Path.GetExtension(receiptImage.FileName).ToLower();
                    string fileName = Guid.NewGuid().ToString() + fileExtension;
                    string imagePath = Path.Combine(wwwrootPath, "images", "receipts");

                    if (!Directory.Exists(imagePath))
                        Directory.CreateDirectory(imagePath);

                    if (existingExpense != null && !string.IsNullOrEmpty(existingExpense.ReceiptUrl))
                    {
                        var oldImagePath = Path.Combine(wwwrootPath, existingExpense.ReceiptUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                            System.IO.File.Delete(oldImagePath);
                    }

                    using var image = Image.Load<Rgba32>(receiptImage.OpenReadStream());
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Mode = ResizeMode.Max,
                        Size = new Size(1200, 1200)
                    }));

                    using var outputStream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create);
                    if (fileExtension == ".png")
                    {
                        image.SaveAsPng(outputStream);
                    }
                    else
                    {
                        image.SaveAsJpeg(outputStream, new JpegEncoder { Quality = 75 });
                    }

                    expenseVM.Expense.ReceiptUrl = $"/images/receipts/{fileName}";
                }
                else if (existingExpense != null)
                {
                    expenseVM.Expense.ReceiptUrl = existingExpense.ReceiptUrl;
                    expenseVM.Expense.AddedBy = existingExpense.AddedBy;
                }

                if (expenseVM.Expense.Id == 0)
                {
                    _unitOfWork.Expense.Add(expenseVM.Expense);
                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم إضافة المصروف بنجاح." : "Expense has been added successfully.";
                }
                else
                {
                    _unitOfWork.Expense.Update(expenseVM.Expense);
                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث المصروف بنجاح." : "Expense has been updated successfully.";
                }

                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }

            // Reload dropdowns if validation fails
            expenseVM.CategoryList = _unitOfWork.ExpenseCategory.GetAll().Select(u => new SelectListItem
            {
                Text = isArabic ? u.NameAr : u.Name,
                Value = u.Id.ToString()
            });

            expenseVM.ChaletList = _unitOfWork.Chalet.GetAll().Select(u => new SelectListItem
            {
                Text = isArabic ? u.NameAr : u.Name,
                Value = u.Id.ToString()
            });

            expenseVM.PaymentMethodList = GetPaymentMethodList();

            return View(expenseVM);
        }

        #region API CALLS
        [HttpGet]
        public IActionResult GetAll(string startDate = null, string endDate = null, int? categoryId = null, int? chaletId = null)
        {
            List<Expense> expensesList = _unitOfWork.Expense
                .GetAll(includeProperties: "Chalet,Category")
                .ToList();

            // Apply filters if provided
            if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out DateTime startDateTime))
            {
                expensesList = expensesList.Where(e => e.Date >= startDateTime).ToList();
            }

            if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out DateTime endDateTime))
            {
                // Set to end of day
                endDateTime = endDateTime.AddHours(23).AddMinutes(59).AddSeconds(59);
                expensesList = expensesList.Where(e => e.Date <= endDateTime).ToList();
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                expensesList = expensesList.Where(e => e.CategoryId == categoryId.Value).ToList();
            }

            if (chaletId.HasValue && chaletId.Value > 0)
            {
                expensesList = expensesList.Where(e => e.ChaletId == chaletId.Value).ToList();
            }

            return Json(new { data = expensesList });
        }

        [HttpGet]
        public IActionResult GetCategories()
        {
            var categories = _unitOfWork.ExpenseCategory.GetAll();
            return Json(categories);
        }

        [HttpGet]
        public IActionResult GetChalets()
        {
            var chalets = _unitOfWork.Chalet.GetAll();
            return Json(chalets);
        }

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var expenseToBeDeleted = _unitOfWork.Expense.Get(u => u.Id == id);
            if (expenseToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            // Delete receipt image if exists
            string wwwrootPath = _webHostEnvironment.WebRootPath;
            if (!string.IsNullOrEmpty(expenseToBeDeleted.ReceiptUrl))
            {
                var oldImagePath = Path.Combine(wwwrootPath, expenseToBeDeleted.ReceiptUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldImagePath)) System.IO.File.Delete(oldImagePath);
            }

            _unitOfWork.Expense.Remove(expenseToBeDeleted);
            _unitOfWork.Save();

            return Json(new { success = true, message = "Delete successful" });
        }
        #endregion

        #region Report Export

        [HttpGet]
        public IActionResult ExportExcel(string startDate = null, string endDate = null, int? categoryId = null, int? chaletId = null)
        {
            var data = BuildExpenseReportData(startDate, endDate, categoryId, chaletId);
            var bytes = _reportService.GenerateExpenseExcel(data);
            var fileName = $"Expenses_{data.Metadata.PeriodStart}_{data.Metadata.PeriodEnd}.xlsx";
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet]
        public IActionResult ExportPdf(string startDate = null, string endDate = null, int? categoryId = null, int? chaletId = null)
        {
            var data = BuildExpenseReportData(startDate, endDate, categoryId, chaletId);
            var bytes = _reportService.GenerateExpensePdf(data);
            var fileName = $"Expenses_{data.Metadata.PeriodStart}_{data.Metadata.PeriodEnd}.pdf";
            return File(bytes, "application/pdf", fileName);
        }

        private ExpenseReportData BuildExpenseReportData(string startDate, string endDate, int? categoryId, int? chaletId)
        {
            var expenses = _unitOfWork.Expense.GetAll(includeProperties: "Chalet,Category").ToList();

            DateTime? start = null, end = null;
            if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var sd)) { start = sd; expenses = expenses.Where(e => e.Date >= sd).ToList(); }
            if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var ed)) { end = ed.AddHours(23).AddMinutes(59).AddSeconds(59); expenses = expenses.Where(e => e.Date <= end.Value).ToList(); }
            if (categoryId.HasValue && categoryId.Value > 0) expenses = expenses.Where(e => e.CategoryId == categoryId.Value).ToList();
            if (chaletId.HasValue && chaletId.Value > 0) expenses = expenses.Where(e => e.ChaletId == chaletId.Value).ToList();

            expenses = expenses.OrderByDescending(e => e.Date).ToList();

            var filterParts = new List<string>();
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                var cat = _unitOfWork.ExpenseCategory.Get(c => c.Id == categoryId.Value);
                if (cat != null) filterParts.Add($"Category: {(isArabic ? cat.NameAr : cat.Name)}");
            }
            if (chaletId.HasValue && chaletId.Value > 0)
            {
                var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId.Value);
                if (chalet != null) filterParts.Add($"Chalet: {(isArabic ? chalet.NameAr : chalet.Name)}");
            }

            return new ExpenseReportData
            {
                Metadata = new ReportMetadata
                {
                    Title = isArabic ? "تقرير النفقات" : "Expenses Report",
                    PeriodStart = start?.ToString("yyyy-MM-dd") ?? expenses.OrderBy(e => e.Date).FirstOrDefault()?.Date.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd"),
                    PeriodEnd = end?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd"),
                    FilterDescription = filterParts.Any() ? string.Join(", ", filterParts) : "",
                    GeneratedAt = DateTime.Now.ToString("dd MMM yyyy HH:mm"),
                    IsRtl = isArabic
                },
                TotalAmount = expenses.Sum(e => e.Amount),
                Items = expenses.Select(e => new ExpenseReportRow
                {
                    Date = e.Date.ToString("dd MMM yyyy"),
                    Category = e.Category != null ? (isArabic ? e.Category.NameAr : e.Category.Name) : "",
                    ChaletName = e.Chalet != null ? (isArabic ? e.Chalet.NameAr : e.Chalet.Name) : (isArabic ? "نفقة عامة" : "General"),
                    Amount = e.Amount,
                    Description = e.Description ?? "",
                    PaymentMethod = e.PaymentMethod ?? "",
                    AddedBy = e.AddedBy ?? ""
                }).ToList()
            };
        }

        #endregion

        // Helper method to get payment methods
        private IEnumerable<SelectListItem> GetPaymentMethodList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Cash", Text = isArabic ? "نقداً" : "Cash" },
                new SelectListItem { Value = "Card", Text = isArabic ? "بطاقة" : "Card" }
            };
        }
    }
}