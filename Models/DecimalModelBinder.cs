using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace VoltageRegulatorApp.Models;

public class DecimalModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        Type modelType = context.Metadata.ModelType;
        if (modelType == typeof(decimal) || modelType == typeof(decimal?))
        {
            return new DecimalModelBinder(modelType);
        }

        return null;
    }
}

public class DecimalModelBinder : IModelBinder
{
    private readonly Type _modelType;

    public DecimalModelBinder(Type modelType)
    {
        _modelType = modelType;
    }

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        ValueProviderResult valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueProviderResult == ValueProviderResult.None)
        {
            bindingContext.Result = ModelBindingResult.Success(null);
            return Task.CompletedTask;
        }

        string? value = valueProviderResult.FirstValue;
        if (string.IsNullOrWhiteSpace(value))
        {
            bindingContext.Result = _modelType == typeof(decimal?)
                ? ModelBindingResult.Success(null)
                : ModelBindingResult.Failed();
            return Task.CompletedTask;
        }

        value = value.Trim().Replace(',', '.');

        if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
        {
            bindingContext.Result = ModelBindingResult.Success(result);
            return Task.CompletedTask;
        }

        bindingContext.ModelState.TryAddModelError(
            bindingContext.ModelName,
            $"The value '{value}' is not valid for {bindingContext.ModelMetadata.DisplayName}.");
        bindingContext.Result = ModelBindingResult.Failed();
        return Task.CompletedTask;
    }
}