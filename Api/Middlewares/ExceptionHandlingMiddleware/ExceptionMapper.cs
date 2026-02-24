using Domain.Exceptions;
using FluentValidation;

namespace Api.Middlewares.ExceptionHandlingMiddleware
{
    public static class ExceptionMapper
    {
        public static (int StatusCode, string Message) GetDetails(Exception exception) => exception switch
        {
            ValidationException e => (
                StatusCodes.Status400BadRequest,
                string.Join(" ", e.Errors.Select(x => x.ErrorMessage))
            ),
            DomainValidationException e => (StatusCodes.Status400BadRequest, e.Message),
            BusinessRuleException e => (StatusCodes.Status400BadRequest, e.Message),
            InvalidOperationException e => (StatusCodes.Status400BadRequest, e.Message),
            UnauthorizedAccessException e => (StatusCodes.Status401Unauthorized, e.Message),
            NotFoundException e => (StatusCodes.Status404NotFound, e.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };
    }
}