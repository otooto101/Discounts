using FormHelper;
using System.Net;
using System.Text.Json;

namespace Web.Extensions
{
    public static class FormHelperResponseExtensions
    {
        public static bool IsAjaxRequest(this HttpRequest request)
        {
            return request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }

        public static async Task WriteFormHelperErrorAsync(this HttpResponse response, string message)
        {
            response.ContentType = "application/json";
            response.StatusCode = (int)HttpStatusCode.OK;

            var formResult = FormResult.CreateErrorResult(message);

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(formResult.Value, options);

            await response.WriteAsync(json);
        }
    }
}
