using Application.Features.Coupons.Commands.RedeemCoupon;
using Application.Interfaces.Repositories;
using Application.UnitTests.Common.Factories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Coupons.Commands
{
    public class RedeemCouponCommandHandlerTests
    {
        private readonly Mock<ICouponRepository> _couponRepositoryMock;
        private readonly RedeemCouponCommandHandler _handler;

        public RedeemCouponCommandHandlerTests()
        {
            _couponRepositoryMock = new Mock<ICouponRepository>();
            _handler = new RedeemCouponCommandHandler(_couponRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_CouponNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var command = new RedeemCouponCommand(1, 10);
            _couponRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Coupon>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Coupon?)null);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            var expectedMessage = string.Format(DomainErrors.Shared.NotFound, nameof(Coupon));
            await act.Should().ThrowAsync<NotFoundException>()
                .WithMessage(expectedMessage);
        }

        [Fact]
        public async Task Handle_AtomicUpdateFails_ShouldThrowDomainValidationException()
        {
            // Arrange
            var command = new RedeemCouponCommand(1, 10);
            var coupon = CouponFactory.CreateWithId(1);

            _couponRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Coupon>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(coupon);

            // Simulate concurrency failure
            _couponRepositoryMock
                .Setup(x => x.RedeemCouponAtomicallyAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            // We use .Contain because the message includes a dynamic DateTime.UtcNow
            await act.Should().ThrowAsync<DomainValidationException>()
                .Where(e => e.Message.Contains(coupon.CouponId.ToString()));
        }

        [Fact]
        public async Task Handle_ValidRequest_ShouldReturnTrue()
        {
            // Arrange
            var command = new RedeemCouponCommand(1, 10);
            var coupon = CouponFactory.CreateWithId(1);

            _couponRepositoryMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Coupon>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(coupon);

            _couponRepositoryMock
                .Setup(x => x.RedeemCouponAtomicallyAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeTrue();
            _couponRepositoryMock.Verify(x => x.RedeemCouponAtomicallyAsync(1, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}