using Domain.Constants;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class Category
    {
        public int CategoryId { get; private set; }
        public string Name { get; private set; }

        private Category() { }

        public Category(string name)
        {
            UpdateName(name);
        }

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainValidationException(DomainErrors.Category.NameEmpty);
            }

            Name = name;
        }
    }
}