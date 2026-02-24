using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Web.Extensions
{
    public static class HttpContextErrorExtensions
    {
        public static void SetTempDataError(this HttpContext context, string errorMessage)
        {
            var factory = context.RequestServices.GetRequiredService<ITempDataDictionaryFactory>();
            var tempData = factory.GetTempData(context);
            tempData["ErrorMessage"] = errorMessage;
        }

        public static void RedirectToSafeFallback(this HttpContext context)
        {
            var referer = context.Request.Headers["Referer"].ToString();

            if (!string.IsNullOrEmpty(referer))
            {
                context.Response.Redirect(referer);
            }
            else
            {
                context.Response.Redirect("/Home/Error");
            }
        }
    }
}
