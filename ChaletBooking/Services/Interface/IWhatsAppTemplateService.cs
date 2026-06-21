using System.Collections.Generic;
using System.Threading.Tasks;

namespace ChaletBooking.Web.Services.Interface
{
    public interface IWhatsAppTemplateService
    {
        Task<string> GetTemplateBodyAsync(string templateKey, string language);
        Task<string> RenderTemplateAsync(string templateKey, string language, Dictionary<string, string> placeholders);
        /// <summary>
        /// Renders both Arabic and English versions of a template and joins them with a separator,
        /// matching the bilingual message format previously used by the hardcoded templates.
        /// </summary>
        Task<string> RenderBilingualAsync(string templateKey, Dictionary<string, string> placeholders);
    }
}
