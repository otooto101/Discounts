using MediatR;

namespace Application.Features.Customers.Commands.UpdateCustomer
{
    public record UpdateCustomerCommand(
                int CustomerId,
                string FirstName,
                string LastName,
                string Email,
                string? Password
            ) : IRequest;
}
