using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;

[Area("Admin")]
[Authorize(Roles = SD.Role_Administrator)]
public class TermsConditionsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    public TermsConditionsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public IActionResult Index()
    {
        var termsConditions = _unitOfWork.TermsConditions.GetAll();
        return View(termsConditions);
    }

    public IActionResult Update(int? id)
    {
        if (id == null || id == 0)
        {
            return NotFound();
        }

        TermsConditions? obj = _unitOfWork.TermsConditions.Get(u => u.Id == id);
        if (obj == null)
        {
            return NotFound();
        }
        return View(obj);
    }

    [HttpPost]
    public IActionResult Update(TermsConditions termsConditions)
    {
        if (ModelState.IsValid)
        {
            _unitOfWork.TermsConditions.Update(termsConditions);
            _unitOfWork.Save();
            TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث المحتوى بنجاح." : "Content was updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View(termsConditions);
    }
}