using MediatR;

namespace Application.Features.Customers.Commands.RegisterCustomer
{
    public record RegisterCustomerCommand(
            string FirstName,
            string LastName,
            string Email,
            string Password
        ) : IRequest<string>;
}
