using Application.Features.Customers.Commands.UpdateCustomer;

namespace Api.Models.Requests
{
    public record UpdateCustomerApiRequest(
        string FirstName,
        string LastName,
        string Email,
        string? Password
    )
    {
        public UpdateCustomerCommand ToCommand(int customerId)
        {
            return new UpdateCustomerCommand(
                customerId,
                FirstName,
                LastName,
                Email,
                Password
            );
        }
    }
}