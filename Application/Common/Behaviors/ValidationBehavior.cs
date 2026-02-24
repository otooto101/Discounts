using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>(
            IEnumerable<IValidator<TRequest>> validators,
            ILogger<ValidationBehavior<TRequest, TResponse>> logger)
            : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        {
            if (validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);
                var validationResults = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, ct)));
                var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();

                if (failures.Count != 0)
                {
                    // Log the failure as a WARNING before throwing
                    var requestName = typeof(TRequest).Name;
                    var errorMessages = failures.Select(x => x.ErrorMessage).ToList();

                    logger.LogWarning("Validation failed for {RequestName}. Errors: {@ErrorMessages}",
                        requestName, errorMessages);

                    throw new ValidationException(failures);
                }
            }
            return await next();
        }
    }
}
