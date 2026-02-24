using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Application.Common.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse>(
            ILogger<LoggingBehavior<TRequest, TResponse>> logger)
            : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;

            logger.LogInformation("[START] Executing {RequestName}", requestName);

            var timer = Stopwatch.StartNew();

            try
            {
                var response = await next();

                timer.Stop();

                if (timer.ElapsedMilliseconds > 500)
                {
                    logger.LogWarning("[PERFORMANCE] The request {RequestName} took {ElapsedMilliseconds}ms to complete.", requestName, timer.ElapsedMilliseconds);
                }
                else
                {
                    logger.LogInformation("[END] {RequestName} completed successfully in {ElapsedMilliseconds}ms", requestName, timer.ElapsedMilliseconds);
                }

                return response;
            }
            catch (Exception)
            {
                timer.Stop();
                logger.LogError("[FAILED] {RequestName} threw an exception after {ElapsedMilliseconds}ms", requestName, timer.ElapsedMilliseconds);
                throw;
            }
        }
    }
}
