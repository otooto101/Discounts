using MediatR;

namespace Application.Features.Merchants.Commands.CreateMerchant
{
    public record CreateMerchantCommand(
            string Email,
            string Password,
            string CompanyName,
            string ContactEmail
        ) : IRequest<int>;
}
