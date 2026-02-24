using Application.Common.Dtos;
using Application.Features.Admin.Queries.GetOfferDetails;
using Application.Interfaces.Repositories;
using Domain.Constants;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Admin.Queries.GetOfferDetails
{
    public class GetAdminOfferDetailsQueryHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepoMock;
        private readonly GetAdminOfferDetailsQueryHandler _handler;

        public GetAdminOfferDetailsQueryHandlerTests()
        {
            _offerRepoMock = new Mock<IOfferRepository>();
            _handler = new GetAdminOfferDetailsQueryHandler(_offerRepoMock.Object);
        }

        #region Happy Path

        [Fact]
        public async Task Handle_WhenOfferExists_ShouldReturnMappedDto()
        {
            // Arrange
            var query = new GetAdminOfferDetailsQuery(OfferId: 1);
            var ct = CancellationToken.None;

            var offer = new Offer("Special Sale", "Description", 100m, 50m, 10,
                DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(5), 1, 1);

            // Mocking the Specification execution
            _offerRepoMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), ct))
                .ReturnsAsync(offer);

            // Act
            var result = await _handler.Handle(query, ct);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<AdminOfferDetailsDto>();

            // Mapster implicitly maps properties with matching names.
            // Assuming your DTO has a Title property:
            // result.Title.Should().Be(offer.Title); 

            _offerRepoMock.Verify(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), ct), Times.Once);
        }

        #endregion

        #region Branch Coverage: Error Scenarios

        [Fact]
        public async Task Handle_WhenOfferDoesNotExist_ShouldThrowNotFoundException()
        {
            // Arrange
            var query = new GetAdminOfferDetailsQuery(OfferId: 99);
            var ct = CancellationToken.None;

            _offerRepoMock
                .Setup(x => x.FirstOrDefaultAsync(It.IsAny<ISpecification<Offer>>(), ct))
                .ReturnsAsync((Offer)null);

            // Act
            Func<Task> act = () => _handler.Handle(query, ct);

            // Assert: Hits the 'if (offer == null)' branch
            var expectedMessage = string.Format(DomainErrors.Shared.NotFound, nameof(Offer));

            await act.Should().ThrowAsync<NotFoundException>()
                     .WithMessage(expectedMessage);
        }

        #endregion
    }
}