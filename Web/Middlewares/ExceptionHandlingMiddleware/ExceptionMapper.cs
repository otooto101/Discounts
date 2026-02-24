using Domain.Exceptions;
using FluentValidation;
using System.Security.Authentication; // Added for AuthenticationException

namespace Web.Middlewares.ExceptionHandlingMiddleware
{
    public static class ExceptionMapper
    {
        public static (int StatusCode, string Message) GetDetails(Exception exception) => exception switch
        {
            // 400 Bad Request: Validation & Business Rules
            ValidationException e => (
                StatusCodes.Status400BadRequest,
                string.Join(" ", e.Errors.Select(x => x.ErrorMessage))
            ),
            DomainValidationException e => (StatusCodes.Status400BadRequest, e.Message),
            BusinessRuleException e => (StatusCodes.Status400BadRequest, e.Message),
            InvalidOperationException e => (StatusCodes.Status400BadRequest, e.Message),

            // 401 Unauthorized
            AuthenticationException e => (StatusCodes.Status401Unauthorized, e.Message),
            UnauthorizedAccessException e => (StatusCodes.Status401Unauthorized, e.Message),

            // 404 Not Found
            NotFoundException e => (StatusCodes.Status404NotFound, e.Message),

            // 500 Internal Server Error: System/Infrastructure Failures
            InfrastructureException e => (StatusCodes.Status500InternalServerError, e.Message),

            // Default fallback
            _ => (StatusCodes.Status500InternalServerError, "An unexpected system error occurred.")
        };
    }
}