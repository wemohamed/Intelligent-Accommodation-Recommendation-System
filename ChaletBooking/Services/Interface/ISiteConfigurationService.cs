using ChaletBooking.Core.Entities;
using System.Threading.Tasks;

namespace ChaletBooking.Web.Services.Interface
{
    public interface ISiteConfigurationService
    {
        Task<SiteConfiguration> GetConfigurationAsync();
        Task UpdateConfigurationAsync(SiteConfiguration configuration);
        void ClearCache();
    }
}
