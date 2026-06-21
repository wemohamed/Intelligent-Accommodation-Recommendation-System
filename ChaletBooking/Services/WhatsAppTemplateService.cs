using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ChaletBooking.Core.Entities;
using ChaletBooking.Infrastructure.Data;
using ChaletBooking.Web.Services.Interface;

namespace ChaletBooking.Web.Services
{
    public class WhatsAppTemplateService : IWhatsAppTemplateService
    {
        private readonly ApplicationDbContext _context;
        private readonly ISiteConfigurationService _siteConfigService;

        public WhatsAppTemplateService(ApplicationDbContext context, ISiteConfigurationService siteConfigService)
        {
            _context = context;
            _siteConfigService = siteConfigService;
        }

        public async Task<string> GetTemplateBodyAsync(string templateKey, string language)
        {
            var template = await _context.WhatsAppTemplates.FirstOrDefaultAsync(t => t.TemplateKey == templateKey);
            if (template == null) return string.Empty;

            return language.ToLower() == "ar" ? template.BodyAr : template.BodyEn;
        }

        public async Task<string> RenderTemplateAsync(string templateKey, string language, Dictionary<string, string> placeholders)
        {
            var body = await GetTemplateBodyAsync(templateKey, language);
            if (string.IsNullOrEmpty(body)) return string.Empty;

            // Fetch Site Config for global placeholders
            var config = await _siteConfigService.GetConfigurationAsync();
            var globalPlaceholders = new Dictionary<string, string>
            {
                { "SiteName", config.SiteName },
                { "SiteNameAr", config.SiteNameAr },
                { "GoogleMapsUrl", config.GoogleMapsUrl }
            };

            // Merge placeholders (local overrides global)
            foreach (var kvp in globalPlaceholders)
            {
                if (!placeholders.ContainsKey(kvp.Key))
                {
                    placeholders[kvp.Key] = kvp.Value;
                }
            }

            // Replace placeholders
            foreach (var kvp in placeholders)
            {
                body = body.Replace("{{" + kvp.Key + "}}", kvp.Value ?? "");
            }

            return body;
        }

        public async Task<string> RenderBilingualAsync(string templateKey, Dictionary<string, string> placeholders)
        {
            // Clone so Arabic render doesn't modify the dict for the English render
            var arPlaceholders = new Dictionary<string, string>(placeholders);
            var enPlaceholders = new Dictionary<string, string>(placeholders);

            var arBody = await RenderTemplateAsync(templateKey, "ar", arPlaceholders);
            var enBody = await RenderTemplateAsync(templateKey, "en", enPlaceholders);

            if (string.IsNullOrEmpty(arBody)) return enBody;
            if (string.IsNullOrEmpty(enBody)) return arBody;

            return arBody + "\n\n---- ************ ----\n\n" + enBody;
        }
    }
}
