using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Web.Services.Interface;
using System.Threading.Tasks;

namespace ChaletBooking.Web.ViewComponents
{
    public class SiteConfigurationViewComponent : ViewComponent
    {
        private readonly ISiteConfigurationService _siteConfigurationService;

        public SiteConfigurationViewComponent(ISiteConfigurationService siteConfigurationService)
        {
            _siteConfigurationService = siteConfigurationService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var config = await _siteConfigurationService.GetConfigurationAsync();
            return View(config);
        }
    }
}
