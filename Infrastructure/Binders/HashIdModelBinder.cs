using Application.Interfaces;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Infrastructure.Binders
{
    public class HashIdModelBinder : IModelBinder
    {
        private readonly IHashIdService _hashIdService;

        public HashIdModelBinder(IHashIdService hashIdService)
        {
            _hashIdService = hashIdService;
        }

        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
            {
                throw new ArgumentNullException(nameof(bindingContext));
            }

            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (valueProviderResult == ValueProviderResult.None)
            {
                return Task.CompletedTask;
            }

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);

            var value = valueProviderResult.FirstValue;

            if (string.IsNullOrEmpty(value))
            {
                return Task.CompletedTask;
            }

            try
            {
                var decodedId = _hashIdService.Decode(value);

                bindingContext.Result = ModelBindingResult.Success(decodedId);
            }
            catch (Exception)
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Invalid ID format.");
            }

            return Task.CompletedTask;
        }
    }
}
