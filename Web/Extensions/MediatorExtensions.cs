using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Web.Extensions
{
    public static class MediatorExtensions
    {
        public static Task<TResponse> SendInParallelAsync<TResponse>(
                    this ControllerBase controller,
                    IRequest<TResponse> request,
                    CancellationToken ct = default)
        {
            var scopeFactory = controller.HttpContext.RequestServices.GetRequiredService<IServiceScopeFactory>();

            return Task.Run(async () =>
            {
                using var scope = scopeFactory.CreateScope();
                var scopedSender = scope.ServiceProvider.GetRequiredService<ISender>();

                return await scopedSender.Send(request, ct);
            }, ct);
        }
    }
}
