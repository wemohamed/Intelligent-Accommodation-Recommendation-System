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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using ChaletBooking.Infrastructure.Repository;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator + "," + SD.Role_BookingCoordinator)]
    public class DinnerExpenseController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly bool isArabic = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";

        public DinnerExpenseController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var dinnerExpenseVM = new DinnerExpenseVM()
            {
                ChaletList = _unitOfWork.Chalet.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                }),
                DinnerOptionList = _unitOfWork.DinnerOption.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                })
            };
            return View(dinnerExpenseVM);
        }

        public IActionResult PaymentTracking()
        {
            var paymentTrackingVM = new DinnerPaymentTrackingVM()
            {
                DinnerOptionList = _unitOfWork.DinnerOption.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                }),
                ChaletList = _unitOfWork.Chalet.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                }),
                DinnerPaymentStatuses = new List<SelectListItem>
                {
                    new SelectListItem { Value = "All", Text = "All" },
                    new SelectListItem { Value = "Unpaid", Text = "Unpaid" },
                    new SelectListItem { Value = "Paid", Text = "Paid" }
                }
            };

            return View(paymentTrackingVM);
        }

        public IActionResult PaymentHistory()
        {
            var paymentHistoryVM = new DinnerPaymentHistoryVM()
            {
                DinnerOptionList = _unitOfWork.DinnerOption.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                }),
                ChaletList = _unitOfWork.Chalet.GetAll().Select(u => new SelectListItem
                {
                    Text = isArabic ? u.NameAr : u.Name,
                    Value = u.Id.ToString()
                }),
                // Set default date range to current month
                StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
                EndDate = DateTime.Now
            };

            return View(paymentHistoryVM);
        }

        [HttpGet]
        public IActionResult ProcessPayment(string selectedIds)
        {
            if (string.IsNullOrEmpty(selectedIds))
            {
                return NotFound();
            }

            var ids = selectedIds.Split(',').Select(int.Parse).ToList();
            var dinnerExpenses = _unitOfWork.BookingDinnerOption.GetAll(
                b => ids.Contains(b.Id),
                includeProperties: "DinnerOption,Booking,Booking.Chalet"
            ).ToList();

            if (dinnerExpenses == null || !dinnerExpenses.Any())
            {
                return NotFound();
            }

            var processPaymentVM = new ProcessDinnerPaymentVM
            {
                SelectedDinnerIds = selectedIds,
                DinnerExpenses = dinnerExpenses,
                TotalAmount = dinnerExpenses.Sum(e => e.PlateCount * e.DinnerOption.ExpensePerPlate),
                PaymentDate = DateTime.Now
            };

            return View(processPaymentVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(ProcessDinnerPaymentVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var dinnerPayment = new DinnerPayment
                    {
                        PaymentDate = model.PaymentDate,
                        PaymentAmount = model.TotalAmount,
                        PaymentNotes = model.PaymentNotes,
                        CreatedDate = DateTime.UtcNow,
                        PaymentMethod = model.PaymentMethod,
                        AddedBy = User.Identity?.Name?.Split('@')[0] ?? " "
                    };

                    if (model.ReceiptImage != null)
                    {
                        dinnerPayment.ReceiptImagePath = await SaveReceiptImage(model.ReceiptImage);
                    }

                    _unitOfWork.DinnerPayment.Add(dinnerPayment);
                    _unitOfWork.Save();

                    // Update payment status for all selected dinner expenses
                    var selectedIds = model.SelectedDinnerIds.Split(',').Select(int.Parse).ToList();
                    var dinnerExpenses = _unitOfWork.BookingDinnerOption.GetAll().Where(
                        b => selectedIds.Contains(b.Id)
                    ).ToList();

                    foreach (var dinnerExpense in dinnerExpenses)
                    {
                        dinnerExpense.IsPaid = true;
                        dinnerExpense.PaymentDate = model.PaymentDate;
                        dinnerExpense.DinnerPaymentId = dinnerPayment.Id;
                        _unitOfWork.BookingDinnerOption.Update(dinnerExpense);
                    }

                    _unitOfWork.Save();

                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تمت معالجة الدفع بنجاح" : "Payment processed successfully";
                    return RedirectToAction(nameof(PaymentHistory));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error processing payment: " + ex.Message);
                }
            }

            // If we got this far, something failed, redisplay form
            // The goal here is to repopulate model.DinnerExpenses for the view.
            List<int> selectedIdsList = new List<int>();

            if (!string.IsNullOrWhiteSpace(model.SelectedDinnerIds))
            {
                try
                {
                    selectedIdsList = model.SelectedDinnerIds
                                           .Split(',')
                                           .Select(idString => int.Parse(idString.Trim()))
                                           .ToList();
                }
                catch (FormatException)
                {
                    selectedIdsList.Clear();
                }
            }
            model.DinnerExpenses = _unitOfWork.BookingDinnerOption.GetAll(
                b => selectedIdsList.Contains(b.Id),
                includeProperties: "DinnerOption,Booking,Booking.Chalet"
            ).ToList();

            return View(model);
        }

        private async Task<string> SaveReceiptImage(IFormFile imageFile)
        {
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "receipts");
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            // Resize and save image
            using (var image = await SixLabors.ImageSharp.Image.LoadAsync(imageFile.OpenReadStream()))
            {
                // Resize to a reasonable size while maintaining aspect ratio
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new SixLabors.ImageSharp.Size(800, 0),
                    Mode = ResizeMode.Max
                }));

                // Save with 75% quality to reduce file size
                await image.SaveAsJpegAsync(filePath, new SixLabors.ImageSharp.Formats.Jpeg.JpegEncoder
                {
                    Quality = 75
                });
            }

            // Return relative path to save in database
            return "/images/receipts/" + fileName;
        }

        #region API CALLS
        [HttpPost]
        public IActionResult GetAll(string startDate = null, string endDate = null,
            int? chaletId = null, int? dinnerOptionId = null, string searchValue = null,
            int draw = 1, int start = 0, int length = 10,
            string sortColumn = "CheckOutDate", string sortDirection = "desc")
        {
            // Start with IQueryable if your repository supports it
            var bookingsQuery = _unitOfWork.Booking
                .GetAll(b => b.Status == BookingStatus.Completed,
                    includeProperties: "BookingDinnerOptions,BookingDinnerOptions.DinnerOption,Chalet")
                .AsQueryable(); // Convert to IQueryable if needed

            // Create a list for all dinner options that match the filter criteria
            List<BookingDinnerOption> allDinnerOptions = new List<BookingDinnerOption>();

            // Get all the bookings first (we'll filter dinner options in memory)
            var bookings = bookingsQuery.ToList();

            // Apply date filters on booking list
            if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out DateTime startDateTime))
            {
                bookings = bookings.Where(b => b.CheckOutDate >= startDateTime).ToList();
            }

            if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out DateTime endDateTime))
            {
                endDateTime = endDateTime.AddHours(23).AddMinutes(59).AddSeconds(59);
                bookings = bookings.Where(b => b.CheckOutDate <= endDateTime).ToList();
            }

            // Collect all dinner options from filtered bookings
            foreach (var booking in bookings)
            {
                if (booking.BookingDinnerOptions != null && booking.BookingDinnerOptions.Any())
                {
                    // Apply dinner option and chalet filters
                    var filteredOptions = booking.BookingDinnerOptions
                        .Where(d => (!chaletId.HasValue || booking.ChaletId == chaletId.Value) &&
                                   (!dinnerOptionId.HasValue || d.DinnerOptionId == dinnerOptionId.Value))
                        .ToList();

                    allDinnerOptions.AddRange(filteredOptions);
                }
            }

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                searchValue = searchValue.ToLower();
                allDinnerOptions = allDinnerOptions.Where(d =>
                    d.Id.ToString().Contains(searchValue) ||
                    (d.Booking.GuestName?.ToLower().Contains(searchValue) == true) ||
                    (d.Booking.Chalet.Name?.ToLower().Contains(searchValue) == true) ||
                    (d.Booking.Chalet.NameAr?.ToLower().Contains(searchValue) == true) ||
                    (d.DinnerOption.Name?.ToLower().Contains(searchValue) == true) ||
                    (d.DinnerOption.NameAr?.ToLower().Contains(searchValue) == true) ||
                    (d.PlateCount.ToString().Contains(searchValue)) ||
                    (d.IsPaid.ToString().ToLower().Contains(searchValue)) ||
                    (d.Booking.CheckOutDate.ToString("yyyy-MM-dd").Contains(searchValue))
                ).ToList();
            }

            // Calculate aggregate values for summary cards
            decimal totalExpenseAmount = allDinnerOptions.Sum(d => d.PlateCount * d.DinnerOption.ExpensePerPlate);
            decimal totalPriceAmount = allDinnerOptions.Sum(d => d.PlateCount * d.DinnerOption.Price);
            decimal thisMonthExpenses = allDinnerOptions
                .Where(d => d.Booking.CheckOutDate.Month == DateTime.Now.Month &&
                           d.Booking.CheckOutDate.Year == DateTime.Now.Year)
                .Sum(d => d.PlateCount * d.DinnerOption.ExpensePerPlate);
            decimal thisMonthPrices = allDinnerOptions
                .Where(d => d.Booking.CheckOutDate.Month == DateTime.Now.Month &&
                           d.Booking.CheckOutDate.Year == DateTime.Now.Year)
                .Sum(d => d.PlateCount * d.DinnerOption.Price);
            int uniqueDinnerOptionsCount = allDinnerOptions
                .Select(d => d.DinnerOptionId)
                .Distinct()
                .Count();

            // Apply sorting
            IEnumerable<BookingDinnerOption> sortedOptions = allDinnerOptions;
            if (!string.IsNullOrEmpty(sortColumn))
            {
                bool isAscending = sortDirection.ToLower() == "asc";

                switch (sortColumn.ToLower())
                {
                    case "id":
                        sortedOptions = isAscending ?
                            allDinnerOptions.OrderBy(d => d.Id) :
                            allDinnerOptions.OrderByDescending(d => d.Id);
                        break;
                    case "checkoutdate":
                        sortedOptions = isAscending ?
                            allDinnerOptions.OrderBy(d => d.Booking.CheckOutDate) :
                            allDinnerOptions.OrderByDescending(d => d.Booking.CheckOutDate);
                        break;
                    case "guestname":
                        sortedOptions = isAscending ?
                            allDinnerOptions.OrderBy(d => d.Booking.GuestName) :
                            allDinnerOptions.OrderByDescending(d => d.Booking.GuestName);
                        break;
                    case "chaletname":
                        sortedOptions = isAscending ?
                            allDinnerOptions.OrderBy(d => d.Booking.Chalet.Name) :
                            allDinnerOptions.OrderByDescending(d => d.Booking.Chalet.Name);
                        break;
                    case "dinnername":
                        sortedOptions = isAscending ?
                            allDinnerOptions.OrderBy(d => d.DinnerOption.Name) :
                            allDinnerOptions.OrderByDescending(d => d.DinnerOption.Name);
                        break;
                    case "platecount":
                        sortedOptions = isAscending ?
                            allDinnerOptions.OrderBy(d => d.PlateCount) :
                            allDinnerOptions.OrderByDescending(d => d.PlateCount);
                        break;
                    case "totalprice":
                        sortedOptions = isAscending ?
                            allDinnerOptions.OrderBy(d => d.PlateCount * d.DinnerOption.Price) :
                            allDinnerOptions.OrderByDescending(d => d.PlateCount * d.DinnerOption.Price);
                        break;
                    case "totalexpense":
                        sortedOptions = isAscending ?
                            allDinnerOptions.OrderBy(d => d.PlateCount * d.DinnerOption.ExpensePerPlate) :
                            allDinnerOptions.OrderByDescending(d => d.PlateCount * d.DinnerOption.ExpensePerPlate);
                        break;
                    case "ispaid":
                        sortedOptions = isAscending ?
                            allDinnerOptions.OrderBy(d => d.IsPaid) :
                            allDinnerOptions.OrderByDescending(d => d.IsPaid);
                        break;
                    default:
                        // Default sort
                        sortedOptions = allDinnerOptions.OrderByDescending(d => d.Booking.CheckOutDate);
                        break;
                }
            }
            else
            {
                // Default sort
                sortedOptions = allDinnerOptions.OrderByDescending(d => d.Booking.CheckOutDate);
            }

            // Calculate total count for pagination
            int recordsTotal = sortedOptions.Count();

            // Apply pagination
            var pagedResults = sortedOptions
                .Skip(start)
                .Take(length)
                .ToList();

            // Transform to output format
            var result = pagedResults.Select(e => new
            {
                id = e.Id,
                bookingId = e.BookingId,
                dinnerOptionId = e.DinnerOptionId,
                dinnerName = isArabic ? e.DinnerOption.NameAr : e.DinnerOption.Name,
                plateCount = e.PlateCount,
                price = e.DinnerOption.Price,
                expensePerPlate = e.DinnerOption.ExpensePerPlate,
                totalExpense = e.PlateCount * e.DinnerOption.ExpensePerPlate,
                totalPrice = e.PlateCount * e.DinnerOption.Price,
                checkoutDate = e.Booking.CheckOutDate.ToString("yyyy-MM-dd"),
                chaletName = isArabic ? e.Booking.Chalet.NameAr : e.Booking.Chalet.Name,
                chaletId = e.Booking.ChaletId,
                guestName = e.Booking.GuestName,
                isPaid = e.IsPaid,
                paymentDate = e.PaymentDate.HasValue ? e.PaymentDate.Value.ToString("yyyy-MM-dd") : null
            }).ToList();

            return Json(new
            {
                draw = draw,
                recordsFiltered = recordsTotal,
                recordsTotal = recordsTotal,
                data = result,
                totalExpenseAmount = totalExpenseAmount,
                totalPriceAmount = totalPriceAmount,
                thisMonthExpenses = thisMonthExpenses,
                thisMonthPrices = thisMonthPrices,
                uniqueDinnerOptionsCount = uniqueDinnerOptionsCount
            });
        }

        [HttpGet]
        public IActionResult GetUnpaidDinnerExpenses(string startDate = null, string endDate = null, int? chaletId = null, int? dinnerOptionId = null, string paymentStatus = "Unpaid")
        {
            // Get all completed bookings with dinner options
            List<Booking> completedBookings = _unitOfWork.Booking
                .GetAll(b => b.Status == BookingStatus.Completed, includeProperties: "BookingDinnerOptions,BookingDinnerOptions.DinnerOption,Chalet")
                .ToList();

            List<BookingDinnerOption> dinnerExpenses = new List<BookingDinnerOption>();

            // Flatten the list to get all dinner options from completed bookings
            foreach (var booking in completedBookings)
            {
                if (booking.BookingDinnerOptions != null && booking.BookingDinnerOptions.Any())
                {
                    dinnerExpenses.AddRange(booking.BookingDinnerOptions);
                }
            }

            // Apply payment status filter
            if (paymentStatus == "Unpaid")
            {
                dinnerExpenses = dinnerExpenses.Where(e => !e.IsPaid).ToList();
            }
            else if (paymentStatus == "Paid")
            {
                dinnerExpenses = dinnerExpenses.Where(e => e.IsPaid).ToList();
            }

            // Apply filters if provided
            if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out DateTime startDateTime))
            {
                dinnerExpenses = dinnerExpenses.Where(e => e.Booking.CheckOutDate >= startDateTime).ToList();
            }

            if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out DateTime endDateTime))
            {
                // Set to end of day
                endDateTime = endDateTime.AddHours(23).AddMinutes(59).AddSeconds(59);
                dinnerExpenses = dinnerExpenses.Where(e => e.Booking.CheckOutDate <= endDateTime).ToList();
            }

            if (chaletId.HasValue && chaletId.Value > 0)
            {
                dinnerExpenses = dinnerExpenses.Where(e => e.Booking.ChaletId == chaletId.Value).ToList();
            }

            if (dinnerOptionId.HasValue && dinnerOptionId.Value > 0)
            {
                dinnerExpenses = dinnerExpenses.Where(e => e.DinnerOptionId == dinnerOptionId.Value).ToList();
            }

            // Calculate total expenses
            decimal totalExpenseAmount = dinnerExpenses.Sum(e => e.PlateCount * e.DinnerOption.ExpensePerPlate);

            // Format the result for DataTable
            var result = dinnerExpenses.Select(e => new
            {
                id = e.Id,
                bookingId = e.BookingId,
                dinnerOptionId = e.DinnerOptionId,
                dinnerName = isArabic ? e.DinnerOption.NameAr : e.DinnerOption.Name,
                plateCount = e.PlateCount,
                expensePerPlate = e.DinnerOption.ExpensePerPlate,
                totalExpense = e.PlateCount * e.DinnerOption.ExpensePerPlate,
                checkoutDate = e.Booking.CheckOutDate.ToString("yyyy-MM-dd"),
                chaletName = isArabic ? e.Booking.Chalet.NameAr : e.Booking.Chalet.Name,
                chaletId = e.Booking.ChaletId,
                guestName = e.Booking.GuestName,
                isPaid = e.IsPaid,
                paymentDate = e.PaymentDate.HasValue ? e.PaymentDate.Value.ToString("yyyy-MM-dd") : null
            }).ToList();

            return Json(new
            {
                data = result,
                totalExpenseAmount = totalExpenseAmount,
                totalUnpaid = dinnerExpenses.Where(e => !e.IsPaid).Sum(e => e.PlateCount * e.DinnerOption.ExpensePerPlate),
                totalPaid = dinnerExpenses.Where(e => e.IsPaid).Sum(e => e.PlateCount * e.DinnerOption.ExpensePerPlate)
            });
        }

        [HttpGet]
        public IActionResult GetPaymentHistory(string startDate = null, string endDate = null,
            int? chaletId = null, int? dinnerOptionId = null,
            int draw = 1, int start = 0, int length = 10)
        {
            // Get all dinner payments
            var query = _unitOfWork.DinnerPayment.GetAll();

            // Apply date filters if provided
            if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out DateTime startDateTime))
            {
                query = query.Where(p => p.PaymentDate >= startDateTime);
            }

            if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out DateTime endDateTime))
            {
                endDateTime = endDateTime.AddHours(23).AddMinutes(59).AddSeconds(59);
                query = query.Where(p => p.PaymentDate <= endDateTime);
            }

            // Get total count for pagination
            int recordsTotal = query.Count();
            int recordsFiltered = recordsTotal;

            // Apply pagination
            var payments = query
                .OrderByDescending(p => p.PaymentDate)
                .Skip(start)
                .Take(length)
                .ToList();

            // Get payment details with dinner expenses
            var paymentsWithDetails = new List<object>();

            foreach (var payment in payments)
            {
                var dinnerExpenses = _unitOfWork.BookingDinnerOption.GetAll(
                    e => e.DinnerPaymentId == payment.Id,
                    includeProperties: "DinnerOption,Booking,Booking.Chalet"
                ).ToList();

                // Apply chalet filter (if applicable)
                if (chaletId.HasValue && chaletId.Value > 0)
                {
                    dinnerExpenses = dinnerExpenses.Where(e => e.Booking.ChaletId == chaletId.Value).ToList();

                    // Skip this payment if no matching expenses are found after filtering
                    if (!dinnerExpenses.Any())
                    {
                        continue;
                    }
                }

                // Apply dinner option filter (if applicable)
                if (dinnerOptionId.HasValue && dinnerOptionId.Value > 0)
                {
                    dinnerExpenses = dinnerExpenses.Where(e => e.DinnerOptionId == dinnerOptionId.Value).ToList();

                    // Skip this payment if no matching expenses are found after filtering
                    if (!dinnerExpenses.Any())
                    {
                        continue;
                    }
                }

                paymentsWithDetails.Add(new
                {
                    payment = new
                    {
                        id = payment.Id,
                        paymentDate = payment.PaymentDate.ToString("yyyy-MM-dd"),
                        paymentAmount = payment.PaymentAmount,
                        paymentMethod = payment.PaymentMethod,
                        addedBy = payment.AddedBy,
                        paymentNotes = payment.PaymentNotes,
                        receiptImagePath = payment.ReceiptImagePath,
                        createdDate = payment.CreatedDate.ToString("yyyy-MM-dd")
                    },
                    dinnerExpenses = dinnerExpenses.Select(e => new
                    {
                        id = e.Id,
                        dinnerName = isArabic ? e.DinnerOption.NameAr : e.DinnerOption.Name,
                        plateCount = e.PlateCount,
                        expensePerPlate = e.DinnerOption.ExpensePerPlate,
                        totalExpense = e.PlateCount * e.DinnerOption.ExpensePerPlate,
                        checkoutDate = e.Booking.CheckOutDate.ToString("yyyy-MM-dd"),
                        chaletName = isArabic ? e.Booking.Chalet.NameAr : e.Booking.Chalet.Name,
                        guestName = e.Booking.GuestName
                    }).ToList(),
                    totalDinnerCount = dinnerExpenses.Count,
                    totalPlateCount = dinnerExpenses.Sum(e => e.PlateCount)
                });
            }

            // If we've filtered payments, recalculate the filtered record count
            if (chaletId.HasValue && chaletId.Value > 0 || dinnerOptionId.HasValue && dinnerOptionId.Value > 0)
            {
                recordsFiltered = paymentsWithDetails.Count;
            }

            // Return in DataTables expected format
            return Json(new
            {
                draw = draw,
                recordsTotal = recordsTotal,
                recordsFiltered = recordsFiltered,
                data = paymentsWithDetails
            });
        }

        [HttpGet]
        public IActionResult GetPaymentDetails(int paymentId)
        {
            var payment = _unitOfWork.DinnerPayment.Get(p => p.Id == paymentId);

            if (payment == null)
            {
                return NotFound();
            }

            var dinnerExpenses = _unitOfWork.BookingDinnerOption.GetAll(
                e => e.DinnerPaymentId == paymentId,
                includeProperties: "DinnerOption,Booking,Booking.Chalet"
            ).ToList();

            var result = new
            {
                payment = new
                {
                    id = payment.Id,
                    paymentDate = payment.PaymentDate.ToString("yyyy-MM-dd"),
                    paymentAmount = payment.PaymentAmount,
                    paymentMethod = payment.PaymentMethod,
                    addedBy = payment.AddedBy,
                    paymentNotes = payment.PaymentNotes,
                    receiptImagePath = payment.ReceiptImagePath,
                    createdDate = payment.CreatedDate.ToString("yyyy-MM-dd")
                },
                dinnerExpenses = dinnerExpenses.Select(e => new
                {
                    id = e.Id,
                    dinnerName = isArabic ? e.DinnerOption.NameAr : e.DinnerOption.Name,
                    plateCount = e.PlateCount,
                    expensePerPlate = e.DinnerOption.ExpensePerPlate,
                    totalExpense = e.PlateCount * e.DinnerOption.ExpensePerPlate,
                    checkoutDate = e.Booking.CheckOutDate.ToString("yyyy-MM-dd"),
                    chaletName = isArabic ? e.Booking.Chalet.NameAr : e.Booking.Chalet.Name,
                    guestName = e.Booking.GuestName
                }).ToList(),
                totalDinnerCount = dinnerExpenses.Count,
                totalPlateCount = dinnerExpenses.Sum(e => e.PlateCount)
            };

            return Json(result);
        }

        [HttpGet]
        public IActionResult GetDinnerOptions()
        {
            var dinnerOptions = _unitOfWork.DinnerOption.GetAll();
            return Json(dinnerOptions);
        }

        [HttpGet]
        public IActionResult GetChalets()
        {
            var chalets = _unitOfWork.Chalet.GetAll();
            return Json(chalets);
        }

        [HttpGet]
        public IActionResult GetSummary(string startDate = null, string endDate = null)
        {
            // Get all completed bookings with dinner options
            var completedBookings = _unitOfWork.Booking
                .GetAll(b => b.Status == BookingStatus.Completed, includeProperties: "BookingDinnerOptions,BookingDinnerOptions.DinnerOption")
                .ToList();

            var dinnerExpenses = new List<BookingDinnerOption>();

            // Flatten the list to get all dinner options from completed bookings
            foreach (var booking in completedBookings)
            {
                if (booking.BookingDinnerOptions != null && booking.BookingDinnerOptions.Any())
                {
                    dinnerExpenses.AddRange(booking.BookingDinnerOptions);
                }
            }

            // Apply date filters if provided
            if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out DateTime startDateTime))
            {
                dinnerExpenses = dinnerExpenses.Where(e => e.Booking.CheckOutDate >= startDateTime).ToList();
            }

            if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out DateTime endDateTime))
            {
                // Set to end of day
                endDateTime = endDateTime.AddHours(23).AddMinutes(59).AddSeconds(59);
                dinnerExpenses = dinnerExpenses.Where(e => e.Booking.CheckOutDate <= endDateTime).ToList();
            }

            // Calculate summary data
            decimal totalExpenseAmount = dinnerExpenses.Sum(e => e.PlateCount * e.DinnerOption.ExpensePerPlate);

            decimal thisMonthExpenses = dinnerExpenses
                .Where(e => e.Booking.CheckOutDate.Month == DateTime.Now.Month && e.Booking.CheckOutDate.Year == DateTime.Now.Year)
                .Sum(e => e.PlateCount * e.DinnerOption.ExpensePerPlate);

            int uniqueDinnerOptionsCount = dinnerExpenses.Select(e => e.DinnerOptionId).Distinct().Count();

            int chaletsWithDinnersCount = dinnerExpenses.Select(e => e.Booking.ChaletId).Distinct().Count();

            // Group by dinner option to show distribution
            var byDinnerOption = dinnerExpenses
                .GroupBy(e => e.DinnerOptionId)
                .Select(g => new {
                    dinnerOptionId = g.Key,
                    dinnerName = isArabic ? g.First().DinnerOption.NameAr : g.First().DinnerOption.Name,
                    totalPlates = g.Sum(e => e.PlateCount),
                    totalExpense = g.Sum(e => e.PlateCount * e.DinnerOption.ExpensePerPlate)
                })
                .ToList();

            // Payment status summary
            decimal totalPaidAmount = dinnerExpenses
                .Where(e => e.IsPaid)
                .Sum(e => e.PlateCount * e.DinnerOption.ExpensePerPlate);

            decimal totalUnpaidAmount = dinnerExpenses
                .Where(e => !e.IsPaid)
                .Sum(e => e.PlateCount * e.DinnerOption.ExpensePerPlate);

            return Json(new
            {
                totalExpenseAmount,
                thisMonthExpenses,
                uniqueDinnerOptionsCount,
                chaletsWithDinnersCount,
                totalPriceAmount = dinnerExpenses.Sum(e => e.PlateCount * e.DinnerOption.Price),
                thisMonthPrices = dinnerExpenses
                    .Where(e => e.Booking.CheckOutDate.Month == DateTime.Now.Month && e.Booking.CheckOutDate.Year == DateTime.Now.Year)
                    .Sum(e => e.PlateCount * e.DinnerOption.Price),
                byDinnerOption,
                totalPaidAmount,
                totalUnpaidAmount,
                paidPercentage = totalExpenseAmount > 0 ? Math.Round((totalPaidAmount / totalExpenseAmount) * 100, 2) : 0
            });
        }
        #endregion
    }
}