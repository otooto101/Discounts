using FormHelper;
using Web.Extensions;

namespace Web.Middlewares.ExceptionHandlingMiddleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, errorMessage) = ExceptionMapper.GetDetails(exception);

            if (statusCode == StatusCodes.Status500InternalServerError)
                _logger.LogError(exception, "CRITICAL SYSTEM ERROR: {Message}", errorMessage);
            else
                _logger.LogWarning("DOMAIN EXCEPTION: {Message}", errorMessage);

            if (context.Request.IsAjaxRequest())
            {
                context.Response.StatusCode = statusCode;
                await context.Response.WriteFormHelperErrorAsync(errorMessage);
            }
            else
            {
                context.SetTempDataError(errorMessage);
                context.RedirectToSafeFallback();
            }
        }
    }
}