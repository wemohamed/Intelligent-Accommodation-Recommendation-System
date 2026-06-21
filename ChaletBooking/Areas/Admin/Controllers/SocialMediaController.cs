using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;

[Area("Admin")]
[Authorize(Roles = SD.Role_Administrator)]
public class SocialMediaController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    public SocialMediaController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public IActionResult Index()
    {
        List<SocialMedia> socialMedia = _unitOfWork.SocialMedia.GetAll().ToList();
        return View(socialMedia);
    }

    public IActionResult Upsert(int? id)
    {
        if (id == null || id == 0)
        {
            return View(new SocialMedia());
        }
        else
        {
            SocialMedia? obj = _unitOfWork.SocialMedia.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }
            return View(obj);
        }
    }

    [HttpPost]
    public IActionResult Upsert(SocialMedia socialMedia)
    {
        if (ModelState.IsValid)
        {
            if (socialMedia.Id == 0)
            {
                _unitOfWork.SocialMedia.Add(socialMedia);
            }
            else
            {
                _unitOfWork.SocialMedia.Update(socialMedia);
            }
            _unitOfWork.Save();
            TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم حفظ وسائل التواصل الاجتماعي بنجاح." : "Social Media has been saved successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View(socialMedia);
    }

    #region API CALLS

    [HttpDelete]
    public IActionResult Delete(int? id)
    {
        var socialMediaToBeDeleted = _unitOfWork.SocialMedia.Get(u => u.Id == id);
        if (socialMediaToBeDeleted == null)
        {
            return Json(new { success = false, message = "Error while deleting" });
        }
        _unitOfWork.SocialMedia.Remove(socialMediaToBeDeleted);
        _unitOfWork.Save();
        return Json(new { success = true, message = "Delete successful" });
    }
    #endregion
}