using Domain.Entities;

namespace Domain.Specifications.Categories
{
    public class GetAllCategoriesSpec : BaseSpecification<Category>
    {
        public GetAllCategoriesSpec()
        {
            Criteria = c => true;
        }
    }
}
