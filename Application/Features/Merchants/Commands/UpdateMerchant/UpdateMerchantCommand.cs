using MediatR;

namespace Application.Features.Merchants.Commands.UpdateMerchant
{
    public record UpdateMerchantCommand(
            int MerchantId,
            string CompanyName,
            string ContactEmail,
            string? NewPassword
        ) : IRequest;
}
