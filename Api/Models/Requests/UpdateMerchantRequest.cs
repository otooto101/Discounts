using Application.Features.Merchants.Commands.UpdateMerchant;

namespace Api.Models.Requests
{
    public record UpdateMerchantRequest(
            string CompanyName,
            string ContactEmail,
            string? NewPassword)
    {
        public UpdateMerchantCommand ToCommand(int merchantId)
        {
            return new UpdateMerchantCommand(
                merchantId,
                CompanyName,
                ContactEmail,
                NewPassword
            );
        }
    }
}
