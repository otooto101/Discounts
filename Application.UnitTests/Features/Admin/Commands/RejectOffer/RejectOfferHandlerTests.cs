using Application.Features.Admin.Commands.RejectOffer;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Admin.Commands.RejectOffer
{
    public class RejectOfferHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepoMock;
        private readonly Mock<IDiscountsUnitOfWork> _uowMock;
        private readonly RejectOfferCommandHandler _handler;

        public RejectOfferHandlerTests()
        {
            _offerRepoMock = new Mock<IOfferRepository>();
            _uowMock = new Mock<IDiscountsUnitOfWork>();
            _handler = new RejectOfferCommandHandler(_offerRepoMock.Object, _uowMock.Object);
        }

        [Fact]
        public async Task Handle_ValidRequest_ShouldRejectAndSave()
        {
            // Arrange
            var offerId = 1;
            var reason = "Price is significantly higher than market average.";
            var command = new RejectOfferCommand(offerId, reason);
            var ct = CancellationToken.None;

            var offer = new Offer("Title", "Desc", 100m, 50m, 10,
                DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(5), 1, 1);

            _offerRepoMock.Setup(x => x.GetByIdAsync(offerId, ct)).ReturnsAsync(offer);

            // Act
            await _handler.Handle(command, ct);

            // Assert
            offer.Status.Should().Be(OfferStatus.Rejected);
            offer.RejectionReason.Should().Be(reason);
            _uowMock.Verify(x => x.SaveChangesAsync(ct), Times.Once);
        }

        [Fact]
        public async Task Handle_OfferNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var command = new RejectOfferCommand(999, "Valid Reason");
            _offerRepoMock.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync((Offer)null);

            // Act
            Func<Task> act = () => _handler.Handle(command, CancellationToken.None);

            // Assert: Hits the 'if (offer == null)' branch
            var expectedMsg = string.Format(DomainErrors.Shared.NotFound, nameof(Offer));
            await act.Should().ThrowAsync<NotFoundException>().WithMessage(expectedMsg);
            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_DomainValidationFails_ShouldForwardException()
        {
            // Arrange
            var offer = new Offer("Title", "Desc", 100m, 50m, 10,
                DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(5), 1, 1);

            offer.Approve(); // Status is now Active, cannot be rejected

            _offerRepoMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(offer);

            // Act
            Func<Task> act = () => _handler.Handle(new RejectOfferCommand(1, "Reason is long enough"), CancellationToken.None);

            // Assert: Verifies that the handler halts on Domain logic failure
            await act.Should().ThrowAsync<InvalidOfferStatusException>();
            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}