using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;

[Area("Admin")]
[Authorize(Roles = SD.Role_Administrator)]
public class ContactInfoController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    public ContactInfoController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public IActionResult Index()
    {
        var contactInfo = _unitOfWork.ContactInfo.GetAll();
        return View(contactInfo);
    }

    public IActionResult Update(int? id)
    {
        if (id == null || id == 0)
        {
            return NotFound();
        }

        ContactInfo? obj = _unitOfWork.ContactInfo.Get(u => u.Id == id);
        if (obj == null)
        {
            return NotFound();
        }
        return View(obj);
    }

    [HttpPost]
    public IActionResult Update(ContactInfo contactInfo)
    {
        if (ModelState.IsValid)
        {
            _unitOfWork.ContactInfo.Update(contactInfo);
            _unitOfWork.Save();
            TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث معلومات الاتصال بنجاح." : "Contact Info updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View(contactInfo);
    }
}