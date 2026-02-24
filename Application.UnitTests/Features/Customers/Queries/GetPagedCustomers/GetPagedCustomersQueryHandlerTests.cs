using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Customers.Queries.GetPagedCustomers;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Customers.Queries
{
    public class GetPagedCustomersQueryHandlerTests
    {
        private readonly Mock<ICustomerRepository> _customerRepoMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly GetPagedCustomersQueryHandler _handler;

        public GetPagedCustomersQueryHandlerTests()
        {
            _customerRepoMock = new Mock<ICustomerRepository>();
            _userRepoMock = new Mock<IUserRepository>();

            _handler = new GetPagedCustomersQueryHandler(
                _customerRepoMock.Object,
                _userRepoMock.Object);
        }

        #region Branch Coverage: Happy Path

        [Fact]
        public async Task Handle_CustomersAndUsersExist_ShouldReturnMappedPaginatedList()
        {
            // Arrange
            var query = CreateQuery(searchTerm: "Doe", pageNumber: 1, pageSize: 10);

            var customers = new List<Customer>
            {
                CreateMockCustomer(1, "auth|1", "John", "Doe"),
                CreateMockCustomer(2, "auth|2", "Jane", "Doe")
            };

            var paginatedCustomers = new PaginatedList<Customer>(customers, count: 2, pageNumber: 1, pageSize: 10);

            var mockUsers = new List<UserBriefDto>
            {
                new UserBriefDto { IdentityId = "auth|1", Email = "john@example.com", IsActive = true },
                new UserBriefDto { IdentityId = "auth|2", Email = "jane@example.com", IsActive = true }
            };

            _customerRepoMock
                .Setup(x => x.GetPaginatedAsync(1, 10, It.IsAny<ISpecification<Customer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedCustomers);

            _userRepoMock
                .Setup(x => x.GetUsersBriefAsync(It.Is<List<string>>(ids => ids.Contains("auth|1") && ids.Contains("auth|2")), It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockUsers);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.TotalCount.Should().Be(2);
            result.Items.Should().HaveCount(2);

            var firstResult = result.Items.First(x => x.CustomerId == 1);
            firstResult.FirstName.Should().Be("John");
            firstResult.Email.Should().Be("john@example.com");
            firstResult.IsActive.Should().BeTrue();
        }

        #endregion

        #region Branch Coverage: Missing User Data Fallback

        [Fact]
        public async Task Handle_UserMissingFromAuthService_ShouldApplyFallbackValues()
        {
            // Arrange
            var query = CreateQuery(pageNumber: 1, pageSize: 10);

            var customers = new List<Customer>
            {
                CreateMockCustomer(1, "auth|ghost", "Ghost", "User")
            };

            var paginatedCustomers = new PaginatedList<Customer>(customers, count: 1, pageNumber: 1, pageSize: 10);

            _customerRepoMock
                .Setup(x => x.GetPaginatedAsync(1, 10, It.IsAny<ISpecification<Customer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedCustomers);

            _userRepoMock
                .Setup(x => x.GetUsersBriefAsync(It.IsAny<List<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<UserBriefDto>());

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Items.Should().ContainSingle();

            var mappedCustomer = result.Items.First();

            mappedCustomer.Email.Should().Be("No Email Found");
            mappedCustomer.IsActive.Should().BeFalse();
        }

        #endregion

        #region Branch Coverage: Empty Results

        [Fact]
        public async Task Handle_NoCustomersFound_ShouldReturnEmptyPaginatedListAndNotCallUserRepo()
        {
            // Arrange
            var query = CreateQuery(pageNumber: 1, pageSize: 10);
            var emptyPaginatedList = new PaginatedList<Customer>(new List<Customer>(), count: 0, pageNumber: 1, pageSize: 10);

            _customerRepoMock
                .Setup(x => x.GetPaginatedAsync(1, 10, It.IsAny<ISpecification<Customer>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(emptyPaginatedList);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.TotalCount.Should().Be(0);
            result.Items.Should().BeEmpty();

            _userRepoMock.Verify(x => x.GetUsersBriefAsync(It.Is<List<string>>(ids => !ids.Any()), It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Helpers

        private static GetPagedCustomersQuery CreateQuery(string? searchTerm = null, int pageNumber = 1, int pageSize = 10)
        {
            return new GetPagedCustomersQuery(new CustomerSearchParameters
            {
                SearchTerm = searchTerm,
                PageNumber = pageNumber,
                PageSize = pageSize
            });
        }

        private static Customer CreateMockCustomer(int id, string identityId, string firstName, string lastName)
        {
            var customer = new Customer(identityId, firstName, lastName);
            customer.SetPrivateProperty(nameof(Customer.CustomerId), id);
            return customer;
        }

        #endregion
    }
}