using FluentValidation;

namespace Application.Features.Customers.Queries.GetPagedCustomers
{
    public class GetPagedCustomersQueryValidator : AbstractValidator<GetPagedCustomersQuery>
    {
        public GetPagedCustomersQueryValidator()
        {
            RuleFor(x => x.Parameters.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(x => x.Parameters.PageSize)
                .InclusiveBetween(1, 100);

            RuleFor(x => x.Parameters.SearchTerm)
                .MaximumLength(50);
        }
    }
}