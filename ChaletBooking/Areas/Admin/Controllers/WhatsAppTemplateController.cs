using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Infrastructure.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator)]
    public class WhatsAppTemplateController : Controller
    {
        private readonly ApplicationDbContext _db;

        public WhatsAppTemplateController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var templates = await _db.WhatsAppTemplates
                .OrderBy(t => t.Id)
                .ToListAsync();
            return View(templates);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var template = await _db.WhatsAppTemplates.FindAsync(id);
            if (template == null) return NotFound();
            return View(template);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(WhatsAppTemplate model)
        {
            if (ModelState.IsValid)
            {
                var template = await _db.WhatsAppTemplates.FindAsync(model.Id);
                if (template == null) return NotFound();

                template.DisplayName = model.DisplayName;
                template.BodyAr = model.BodyAr;
                template.BodyEn = model.BodyEn;
                template.LastModified = DateTime.UtcNow;

                await _db.SaveChangesAsync();
                TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث القالب بنجاح" : "Template updated successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}
