using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Web.Services.Interface;
using ChaletBooking.Web.ViewModels;

namespace ChaletBooking.Web.Controllers
{
    public class BaseController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public BaseController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            var siteConfigService = context.HttpContext.RequestServices
                .GetService<ISiteConfigurationService>();
            var siteConfig = siteConfigService?.GetConfigurationAsync().GetAwaiter().GetResult();

            var layoutVM = new LayoutVM
            {
                contactInfo = _unitOfWork.ContactInfo.Get(null),
                socialMedia = _unitOfWork.SocialMedia.GetAll(),
                chalets = _unitOfWork.Chalet.GetAll(),
                IsChaletDirectoryEnabled = siteConfig?.IsChaletDirectoryEnabled ?? false,
                IsCalendarFilterEnabled = siteConfig?.IsCalendarFilterEnabled ?? false
            };

            ViewBag.LayoutVM = layoutVM;
        }
    }
}
