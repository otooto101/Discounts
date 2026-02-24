using Application.Features.Admin.Commands.ApproveOffer;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Admin.Commands.ApproveOffer
{
    public class ApproveOfferHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepoMock;
        private readonly Mock<IDiscountsUnitOfWork> _uowMock;
        private readonly ApproveOfferCommandHandler _handler;

        public ApproveOfferHandlerTests()
        {
            _offerRepoMock = new Mock<IOfferRepository>();
            _uowMock = new Mock<IDiscountsUnitOfWork>();
            _handler = new ApproveOfferCommandHandler(_offerRepoMock.Object, _uowMock.Object);
        }

        #region Happy Path

        [Fact]
        public async Task Handle_ExistingPendingOffer_ShouldApproveAndSave()
        {
            // Arrange
            var offerId = 1;
            var command = new ApproveOfferCommand(offerId);
            var ct = CancellationToken.None;

            var offer = new Offer("Flash Sale", "Limited time offer", 100m, 80m, 50,
                DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(5), 1, 1);

            _offerRepoMock.Setup(x => x.GetByIdAsync(offerId, ct))
                         .ReturnsAsync(offer);

            // Act
            await _handler.Handle(command, ct);

            // Assert
            offer.Status.Should().Be(OfferStatus.Active); // verify state change
            _uowMock.Verify(x => x.SaveChangesAsync(ct), Times.Once); // verify persistence orchestration
        }

        #endregion

        #region Branch Coverage: Error Scenarios

        [Fact]
        public async Task Handle_OfferNotFound_ShouldThrowNotFoundExceptionWithSyncedMessage()
        {
            // Arrange
            var offerId = 999;
            var command = new ApproveOfferCommand(offerId);
            var ct = CancellationToken.None;

            _offerRepoMock.Setup(x => x.GetByIdAsync(offerId, ct))
                         .ReturnsAsync((Offer)null);

            // Act
            Func<Task> act = () => _handler.Handle(command, ct);

            // Assert: Branch - if (offer == null) 
            var expectedMessage = string.Format(DomainErrors.Shared.NotFound, nameof(Offer));

            await act.Should().ThrowAsync<NotFoundException>()
                     .WithMessage(expectedMessage);

            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_OfferInInvalidStatus_ShouldPropagateDomainExceptionAndAbortSave()
        {
            // Arrange
            var offerId = 1;
            var command = new ApproveOfferCommand(offerId);
            var ct = CancellationToken.None;

            var offer = new Offer("Title", "Desc", 100m, 50m, 10,
                DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2), 1, 1);

            offer.Approve(); // Status is now Active

            _offerRepoMock.Setup(x => x.GetByIdAsync(offerId, ct))
                         .ReturnsAsync(offer);

            // Act
            Func<Task> act = () => _handler.Handle(command, ct);

            // Assert: Verifies that Handler doesn't swallow Domain Exceptions 
            // and halts before SaveChangesAsync
            await act.Should().ThrowAsync<InvalidOfferStatusException>();

            _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        #endregion
    }
}