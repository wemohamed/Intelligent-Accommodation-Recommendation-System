using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.Services.Interface;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ChaletBooking.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Administrator)]
    public class SiteConfigurationController : Controller
    {
        private readonly ISiteConfigurationService _siteConfigService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SiteConfigurationController(ISiteConfigurationService siteConfigService, IWebHostEnvironment webHostEnvironment)
        {
            _siteConfigService = siteConfigService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var config = await _siteConfigService.GetConfigurationAsync();
            return View(config);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SiteConfiguration siteConfig,
            IFormFile? logoFile,
            IFormFile? iconFile,
            IFormFile? heroFallbackImageFile,
            IFormFile? aboutImage1File,
            IFormFile? aboutImage2File,
            IFormFile? aboutImage3File,
            IFormFile? paymentLogosImageFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (logoFile != null) siteConfig.LogoUrl = await ProcessFileUpload(logoFile, "images");
                    if (iconFile != null) siteConfig.IconUrl = await ProcessFaviconUpload(iconFile);
                    
                    // if (heroVideoFile != null) siteConfig.HeroVideoUrl = await ProcessFileUpload(heroVideoFile, "videos");
                    if (heroFallbackImageFile != null) siteConfig.HeroFallbackImageUrl = await ProcessFileUpload(heroFallbackImageFile, "images");
                    
                    if (aboutImage1File != null) siteConfig.AboutImageUrl1 = await ProcessFileUpload(aboutImage1File, "images");
                    if (aboutImage2File != null) siteConfig.AboutImageUrl2 = await ProcessFileUpload(aboutImage2File, "images");
                    if (aboutImage3File != null) siteConfig.AboutImageUrl3 = await ProcessFileUpload(aboutImage3File, "images");
                    
                    if (paymentLogosImageFile != null) siteConfig.PaymentLogosImageUrl = await ProcessFileUpload(paymentLogosImageFile, "images");

                    await _siteConfigService.UpdateConfigurationAsync(siteConfig);
                    TempData["success"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") ? "تم تحديث الإعداد بنجاح" : "Configuration updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["error"] = CultureInfo.CurrentCulture.Name.StartsWith("ar") 
                        ? "حدث خطأ أثناء تحميل الملفات: " + ex.Message
                        : "An error occurred while uploading files: " + ex.Message;
                }
            }
            return View(siteConfig);
        }

        private async Task<string> ProcessFileUpload(IFormFile file, string folderName)
        {
            // Validate file
            if (file.Length == 0)
                throw new InvalidOperationException("File is empty");
            
            const long maxFileSize = 10 * 1024 * 1024; // 10MB limit
            if (file.Length > maxFileSize)
                throw new InvalidOperationException($"File size exceeds maximum limit of {maxFileSize / 1024 / 1024}MB");

            string wwwrootPath = _webHostEnvironment.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string folderPath = Path.Combine(wwwrootPath, folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string filePath = Path.Combine(folderPath, fileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return @"/" + folderName + "/" + fileName;
        }

        private async Task<string> ProcessFaviconUpload(IFormFile file)
        {
            string wwwrootPath = _webHostEnvironment.WebRootPath;
            // The standard location for the site icon
            string fileName = "favicon.ico";
            string filePath = Path.Combine(wwwrootPath, fileName);

            // Overwrite the existing file if it exists
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Return the root path (adding a timestamp helps bust browser cache)
            return "/" + fileName + "?v=" + DateTime.Now.Ticks;
        }
    }
}
