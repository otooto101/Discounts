using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Merchants.Queries.GetPagedMerchants;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetPagedMerchantsQueryHandlerTests
    {
        private readonly Mock<IMerchantRepository> _merchantRepoMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly GetPagedMerchantsQueryHandler _handler;

        public GetPagedMerchantsQueryHandlerTests()
        {
            _merchantRepoMock = new Mock<IMerchantRepository>();
            _userRepoMock = new Mock<IUserRepository>();

            _handler = new GetPagedMerchantsQueryHandler(
                _merchantRepoMock.Object,
                _userRepoMock.Object);
        }

        #region Branch Coverage: Happy Path

        [Fact]
        public async Task Handle_MerchantsAndUsersExist_ShouldReturnMappedPaginatedList()
        {
            // Arrange
            var query = CreateQuery(searchTerm: "Acme", pageNumber: 1, pageSize: 10);

            var merchants = new List<Merchant>
            {
                CreateMockMerchant(1, "auth|1", "Acme Corp", "contact@acme.com"),
                CreateMockMerchant(2, "auth|2", "Acme Logistics", "info@acmelogistics.com")
            };

            var paginatedMerchants = new PaginatedList<Merchant>(merchants, count: 2, pageNumber: 1, pageSize: 10);

            // Assuming UserBriefDto has these properties based on previous implementations
            var mockUsers = new List<UserBriefDto>
            {
                new UserBriefDto { IdentityId = "auth|1", Email = "admin@acme.com", IsActive = true },
                new UserBriefDto { IdentityId = "auth|2", Email = "admin@acmelogistics.com", IsActive = true }
            };

            _merchantRepoMock
                .Setup(x => x.GetPaginatedAsync(1, 10, It.IsAny<ISpecification<Merchant>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedMerchants);

            _userRepoMock
                .Setup(x => x.GetUsersBriefAsync(It.Is<List<string>>(ids => ids.Contains("auth|1") && ids.Contains("auth|2")), It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockUsers);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.TotalCount.Should().Be(2);
            result.Items.Should().HaveCount(2);

            // Verify mapping behavior including cross-referencing the Auth data
            var firstResult = result.Items.First(x => x.MerchantId == 1);
            firstResult.CompanyName.Should().Be("Acme Corp");
            firstResult.ContactEmail.Should().Be("contact@acme.com");
            firstResult.LoginEmail.Should().Be("admin@acme.com");
            firstResult.IsActive.Should().BeTrue();
        }

        #endregion

        #region Branch Coverage: Missing User Data Fallback

        [Fact]
        public async Task Handle_UserMissingFromAuthService_ShouldApplyFallbackValues()
        {
            // Arrange
            var query = CreateQuery(pageNumber: 1, pageSize: 10);

            var merchants = new List<Merchant>
            {
                CreateMockMerchant(1, "auth|ghost", "Ghost Corp", "ghost@corp.com")
            };

            var paginatedMerchants = new PaginatedList<Merchant>(merchants, count: 1, pageNumber: 1, pageSize: 10);

            _merchantRepoMock
                .Setup(x => x.GetPaginatedAsync(1, 10, It.IsAny<ISpecification<Merchant>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedMerchants);

            // Simulate the Auth Repository returning NO matching users for the IdentityIds
            _userRepoMock
                .Setup(x => x.GetUsersBriefAsync(It.IsAny<List<string>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<UserBriefDto>());

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Items.Should().ContainSingle();

            var mappedMerchant = result.Items.First();

            mappedMerchant.LoginEmail.Should().Be("N/A");
            mappedMerchant.IsActive.Should().BeFalse();
        }

        #endregion

        #region Branch Coverage: Empty Results

        [Fact]
        public async Task Handle_NoMerchantsFound_ShouldReturnEmptyPaginatedList()
        {
            // Arrange
            var query = CreateQuery(pageNumber: 1, pageSize: 10);
            var emptyPaginatedList = new PaginatedList<Merchant>(new List<Merchant>(), count: 0, pageNumber: 1, pageSize: 10);

            _merchantRepoMock
                .Setup(x => x.GetPaginatedAsync(1, 10, It.IsAny<ISpecification<Merchant>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(emptyPaginatedList);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.TotalCount.Should().Be(0);
            result.Items.Should().BeEmpty();

            // Verification: The handler does not have a guard clause to return early if no merchants are found
            // Therefore, GetUsersBriefAsync WILL be called with an empty list. We should verify this behavior
            _userRepoMock.Verify(x => x.GetUsersBriefAsync(It.Is<List<string>>(ids => !ids.Any()), It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion

        #region Helpers

        private static GetPagedMerchantsQuery CreateQuery(string? searchTerm = null, int pageNumber = 1, int pageSize = 10)
        {
            return new GetPagedMerchantsQuery
            {
                SearchTerm = searchTerm,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        private static Merchant CreateMockMerchant(int id, string identityId, string companyName, string contactEmail)
        {
            var merchant = new Merchant(identityId, companyName, contactEmail);
            merchant.SetPrivateProperty(nameof(Merchant.MerchantId), id);
            return merchant;
        }

        #endregion
    }
}