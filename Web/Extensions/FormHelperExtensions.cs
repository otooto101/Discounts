using FormHelper;
using Microsoft.Extensions.DependencyInjection;

namespace Web.Extensions
{
    public static class FormHelperExtensions
    {
        public static IMvcBuilder AddCustomFormHelper(this IMvcBuilder builder)
        {
            builder.AddMvcOptions(options =>
            {
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            });

            builder.AddFormHelper(options =>
            {
                options.CheckTheFormFieldsMessage = "Please check the form fields.";
                options.RedirectDelay = 1500;
                options.ToastrDefaultPosition = ToastrPosition.TopRight;
                options.EmbeddedFiles = true;
            });

            return builder;
        }
    }
}