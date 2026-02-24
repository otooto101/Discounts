using Api.Extensions;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Api.Middlewares.ExceptionHandlingMiddleware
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

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = statusCode;

            string jsonResponse;

            if (exception is FluentValidation.ValidationException validationEx)
            {
                var problemDetails = validationEx.ToProblemDetails(context);
                jsonResponse = JsonSerializer.Serialize(problemDetails);
            }
            else
            {
                var problemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = GetTitleForStatusCode(statusCode),
                    Detail = errorMessage,
                    Instance = context.Request.Path
                };
                jsonResponse = JsonSerializer.Serialize(problemDetails);
            }

            await context.Response.WriteAsync(jsonResponse);
        }

        private static string GetTitleForStatusCode(int statusCode) => statusCode switch
        {
            400 => "Bad Request",
            401 => "Unauthorized",
            404 => "Not Found",
            500 => "Internal Server Error",
            _ => "An Error Occurred"
        };
    }
}