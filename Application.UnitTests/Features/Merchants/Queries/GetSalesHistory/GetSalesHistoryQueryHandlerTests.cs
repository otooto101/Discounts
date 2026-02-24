using Application.Common.Mappings;
using Application.Common.Models;
using Application.Features.Merchants.Queries.GetSalesHistory;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;
using TestUtilities.Extensions;

namespace Application.UnitTests.Features.Merchants.Queries
{
    public class GetSalesHistoryQueryHandlerTests
    {
        private readonly Mock<ICouponRepository> _couponRepositoryMock;
        private readonly Mock<IHashIdService> _hashIdMock;
        private readonly GetSalesHistoryQueryHandler _handler;

        public GetSalesHistoryQueryHandlerTests()
        {
            _couponRepositoryMock = new Mock<ICouponRepository>();
            _hashIdMock = new Mock<IHashIdService>();

            _hashIdMock.Setup(x => x.Encode(It.IsAny<int>()))
                       .Returns((int id) => id.ToString());

            MappingConfig.Configure(_hashIdMock.Object);

            _handler = new GetSalesHistoryQueryHandler(_couponRepositoryMock.Object);
        }

        #region Branch Coverage: Success Path & Mapster Execution

        [Fact]
        public async Task Handle_ValidQuery_ShouldMapParametersFetchDataAndReturnPaginatedDtos()
        {
            // Arrange
            var query = new GetSalesHistoryQuery(
                MerchantId: 1,
                CouponCode: "SAVE10",
                StartDate: DateTime.UtcNow.AddDays(-10),
                EndDate: DateTime.UtcNow,
                PageNumber: 2,
                PageSize: 5);

            var mockCoupons = new List<Coupon>
            {
                CreateMockCoupon(couponId: 1, customerId: 100, offerId: 200),
                CreateMockCoupon(couponId: 2, customerId: 101, offerId: 201)
            };

            var pagedResult = new PaginatedList<Coupon>(mockCoupons, count: 12, pageNumber: 2, pageSize: 5);

            _couponRepositoryMock
                .Setup(x => x.GetPaginatedAsync(
                    query.PageNumber,
                    query.PageSize,
                    It.IsAny<ISpecification<Coupon>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Items.Should().HaveCount(2);

            var firstItem = result.Items.First();

            firstItem.CouponId.Should().Be("1");

            firstItem.CouponCode.Should().NotBeNullOrEmpty();
            firstItem.CustomerName.Should().Be("John Doe");
            firstItem.DiscountTitle.Should().Be("VIP Discount");

            _couponRepositoryMock.Verify(x => x.GetPaginatedAsync(
                query.PageNumber,
                query.PageSize,
                It.Is<ISpecification<Coupon>>(s => s != null),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        #endregion

        #region Branch Coverage: Empty Results

        [Fact]
        public async Task Handle_NoSalesFound_ShouldReturnEmptyPaginatedList()
        {
            // Arrange
            var query = new GetSalesHistoryQuery(MerchantId: 1, null, null, null, 1, 10);
            var emptyResult = new PaginatedList<Coupon>(new List<Coupon>(), count: 0, pageNumber: 1, pageSize: 10);

            _couponRepositoryMock
                .Setup(x => x.GetPaginatedAsync(
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<ISpecification<Coupon>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(emptyResult);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Items.Should().BeEmpty();
            result.TotalCount.Should().Be(0);
        }

        #endregion

        #region Helpers

        private static Coupon CreateMockCoupon(int couponId, int customerId, int offerId)
        {
            var coupon = new Coupon(customerId, offerId);

            coupon.SetPrivateProperty(nameof(Coupon.CouponId), couponId);

            var customer = (Customer)Activator.CreateInstance(typeof(Customer), nonPublic: true)!;
            customer.SetPrivateProperty(nameof(Customer.FirstName), "John");
            customer.SetPrivateProperty(nameof(Customer.LastName), "Doe");

            var offer = (Offer)Activator.CreateInstance(typeof(Offer), nonPublic: true)!;
            offer.SetPrivateProperty(nameof(Offer.Title), "VIP Discount");
            offer.SetPrivateProperty(nameof(Offer.DiscountedPrice), 25.00m);

            coupon.SetPrivateProperty(nameof(Coupon.Customer), customer);
            coupon.SetPrivateProperty(nameof(Coupon.Offer), offer);

            return coupon;
        }

        #endregion
    }
}