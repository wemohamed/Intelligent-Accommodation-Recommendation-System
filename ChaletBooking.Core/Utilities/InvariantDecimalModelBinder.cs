using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Globalization;


namespace ChaletBooking.Core.Utilities
{
    public class InvariantDecimalModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext context)
        {
            var valueResult = context.ValueProvider.GetValue(context.ModelName);
            if (valueResult == ValueProviderResult.None)
                return Task.CompletedTask;

            context.ModelState.SetModelValue(context.ModelName, valueResult);

            var raw = valueResult.FirstValue;

            if (string.IsNullOrWhiteSpace(raw))
                return Task.CompletedTask;

            if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var value))
            {
                context.Result = ModelBindingResult.Success(value);
            }
            else
            {
                context.ModelState.AddModelError(context.ModelName, "Invalid number format.");
            }

            return Task.CompletedTask;
        }
    }

}
