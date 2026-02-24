using Application.Features.Coupons.Queries.GetMyCoupons;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using FluentAssertions;
using Moq;
using System.Reflection;

namespace Application.UnitTests.Features.Coupons.Queries
{
    public class GetMyCouponsHandlerTests
    {
        private readonly Mock<ICouponRepository> _couponRepositoryMock;
        private readonly Mock<IParallelTaskRunner> _parallelRunnerMock;
        private readonly GetMyCouponsHandler _handler;

        public GetMyCouponsHandlerTests()
        {
            _couponRepositoryMock = new Mock<ICouponRepository>();
            _parallelRunnerMock = new Mock<IParallelTaskRunner>();

            _handler = new GetMyCouponsHandler(_couponRepositoryMock.Object, _parallelRunnerMock.Object);
        }

        #region Branch 1: Active Tab & Full Dictionary

        [Fact]
        public async Task Handle_ActiveTab_WithFullCounts_ShouldReturnCorrectDtoAndPagination()
        {
            // Arrange
            var query = new GetMyCouponsQuery(CustomerId: 1, Tab: CouponStatus.Active, PageNumber: 1, PageSize: 10);
            var mockCoupons = new List<Coupon> { CreateMockCoupon(1), CreateMockCoupon(2) };

            var fullCountsDict = new Dictionary<CouponStatus, int>
            {
                { CouponStatus.Active, 5 },
                { CouponStatus.Redeemed, 3 },
                { CouponStatus.Expired, 2 }
            };

            SetupMocks(mockCoupons, fullCountsDict);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.CurrentTab.Should().Be(CouponStatus.Active);
            result.ActiveCount.Should().Be(5);
            result.UsedCount.Should().Be(3);
            result.ExpiredCount.Should().Be(2);

            // Verify Pagination Math
            result.Coupons.TotalCount.Should().Be(5); // Because ActiveCount is 5
            result.Coupons.TotalPages.Should().Be(1);
            result.Coupons.HasNextPage.Should().BeFalse();
            result.Coupons.HasPreviousPage.Should().BeFalse();
            result.Coupons.Items.Should().HaveCount(2);
        }

        #endregion

        #region Branch 2: Redeemed Tab & Empty Dictionary (Fallback test)

        [Fact]
        public async Task Handle_RedeemedTab_WithEmptyCounts_ShouldDefaultToZeros()
        {
            // Arrange
            var query = new GetMyCouponsQuery(CustomerId: 1, Tab: CouponStatus.Redeemed, PageNumber: 1, PageSize: 10);

            // Empty dict tests the GetValueOrDefault fallback logic
            var emptyCountsDict = new Dictionary<CouponStatus, int>();

            SetupMocks(new List<Coupon>(), emptyCountsDict);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.CurrentTab.Should().Be(CouponStatus.Redeemed);
            result.ActiveCount.Should().Be(0);
            result.UsedCount.Should().Be(0);
            result.ExpiredCount.Should().Be(0);

            result.Coupons.TotalCount.Should().Be(0); // Uses UsedCount
            result.Coupons.Items.Should().BeEmpty();
        }

        #endregion

        #region Branch 3: Expired Tab & Partial Dictionary

        [Fact]
        public async Task Handle_ExpiredTab_WithPartialCounts_ShouldCalculateTotalPagesCorrectly()
        {
            // Arrange
            // Testing page 2 of 5 items per page (simulating 13 total items)
            var query = new GetMyCouponsQuery(CustomerId: 1, Tab: CouponStatus.Expired, PageNumber: 2, PageSize: 5);

            var partialCountsDict = new Dictionary<CouponStatus, int>
            {
                { CouponStatus.Expired, 13 } // Missing Active and Redeemed
            };

            SetupMocks(new List<Coupon> { CreateMockCoupon(1), CreateMockCoupon(2) }, partialCountsDict);

            // Act
            var result = await _handler.Handle(query, CancellationToken.None);

            // Assert
            result.CurrentTab.Should().Be(CouponStatus.Expired);
            result.ActiveCount.Should().Be(0); // Fallback applied
            result.UsedCount.Should().Be(0);   // Fallback applied
            result.ExpiredCount.Should().Be(13);

            // Verify Pagination Logic for page 2
            result.Coupons.TotalCount.Should().Be(13);
            result.Coupons.TotalPages.Should().Be(3); // ceil(13/5)
            result.Coupons.PageNumber.Should().Be(2);
            result.Coupons.HasPreviousPage.Should().BeTrue();
            result.Coupons.HasNextPage.Should().BeTrue();
        }

        #endregion

        #region Helpers

        private void SetupMocks(List<Coupon> returnedCoupons, Dictionary<CouponStatus, int> returnedCounts)
        {
            _couponRepositoryMock
                .Setup(x => x.ListAsync(It.IsAny<ISpecification<Coupon>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedCoupons);

            _parallelRunnerMock
                .Setup(x => x.RunAsync(It.IsAny<Func<ICouponRepository, Task<Dictionary<CouponStatus, int>>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedCounts);
        }

        private static Coupon CreateMockCoupon(int id)
        {
            var coupon = (Coupon)Activator.CreateInstance(typeof(Coupon), nonPublic: true)!;

            typeof(Coupon)
                .GetProperty(nameof(Coupon.CouponId), BindingFlags.Public | BindingFlags.Instance)
                ?.SetValue(coupon, id);

            return coupon;
        }

        #endregion
    }
}