using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ChaletBooking.Core.Entities;
using ChaletBooking.Infrastructure.Data;
using ChaletBooking.Web.Services.Interface;

namespace ChaletBooking.Web.Services
{
    public class SiteConfigurationService(ApplicationDbContext context, IMemoryCache cache) : ISiteConfigurationService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMemoryCache _cache = cache;
        private const string CacheKey = "SiteConfiguration";

        public async Task<SiteConfiguration> GetConfigurationAsync()
        {
            if (!_cache.TryGetValue(CacheKey, out SiteConfiguration config))
            {
                config = await _context.SiteConfigurations.FirstOrDefaultAsync();

                if (config == null)
                {
                    // Fallback or handle appropriately. 
                    // Ideally, it should be seeded.
                    config = new SiteConfiguration 
                    { 
                        SiteName = "Chalets",
                        SiteNameAr = "شاليهات"
                    };
                }

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromHours(1));

                _cache.Set(CacheKey, config, cacheEntryOptions);
            }
            return config;
        }

        public async Task UpdateConfigurationAsync(SiteConfiguration configuration)
        {
            _context.SiteConfigurations.Update(configuration);
            await _context.SaveChangesAsync();
            _cache.Remove(CacheKey);
        }

        public void ClearCache()
        {
            _cache.Remove(CacheKey);
        }
    }
}
