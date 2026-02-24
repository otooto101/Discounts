using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using Web.Validators;
using FormHelper;

namespace Web.Extensions
{
    public static class ValidationExtensions
    {
        public static IMvcBuilder AddWebValidation(this IMvcBuilder builder)
        {
            builder.AddMvcOptions(options =>
            {
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            });

            builder.Services.AddValidatorsFromAssemblyContaining<PaymentViewModelValidator>();

            builder.Services.AddFluentValidationAutoValidation(configuration =>
            {
                configuration.DisableBuiltInModelValidation = true;
            });

            return builder;
        }
    }
}
