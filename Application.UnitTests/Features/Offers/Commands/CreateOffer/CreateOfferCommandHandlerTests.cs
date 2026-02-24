using Application.Common.Mappings;
using Application.Features.Offers.Commands.CreateOffer;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Offers.Commands
{
    public class CreateOfferCommandHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepositoryMock;
        private readonly Mock<IDiscountsUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IHashIdService> _hashIdMock;
        private readonly Mock<IFileStorageService> _fileServiceMock;
        private readonly CreateOfferCommandHandler _handler;

        public CreateOfferCommandHandlerTests()
        {
            _offerRepositoryMock = new Mock<IOfferRepository>();
            _unitOfWorkMock = new Mock<IDiscountsUnitOfWork>();
            _hashIdMock = new Mock<IHashIdService>();
            _fileServiceMock = new Mock<IFileStorageService>();

            _hashIdMock.Setup(x => x.Encode(It.IsAny<int>())).Returns("hashed_id_123");

            MappingConfig.Configure(_hashIdMock.Object);

            _handler = new CreateOfferCommandHandler(
                _offerRepositoryMock.Object,
                _unitOfWorkMock.Object,
                _hashIdMock.Object,
                _fileServiceMock.Object);
        }

        [Fact]
        public async Task Handle_WithNewImageBase64_ShouldProcessUploadAndMapOffer()
        {
            // Arrange
            var command = CreateValidCommand();
            command.NewImageBase64 = "dGVzdA==";
            command.ImageFileName = null;

            var expectedUploadedPath = "uploads/offers/new_image.png";

            _fileServiceMock
                .Setup(x => x.SaveFileAsync(
                    It.IsAny<Stream>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedUploadedPath);

            Offer? capturedOffer = null;

            _offerRepositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Offer>(), It.IsAny<CancellationToken>()))
                .Callback<Offer, CancellationToken>((offer, _) => capturedOffer = offer)
                .ReturnsAsync((Offer offer, CancellationToken _) => offer);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be("hashed_id_123");
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            capturedOffer.Should().NotBeNull();
            capturedOffer!.ImageFile.Should().Be(expectedUploadedPath);
        }

        [Fact]
        public async Task Handle_WithoutNewImageBase64_ShouldRetainExistingImageName()
        {
            // Arrange
            var command = CreateValidCommand();
            command.NewImageBase64 = null;
            command.ImageFileName = "existing_image.png";

            Offer? capturedOffer = null;

            _offerRepositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Offer>(), It.IsAny<CancellationToken>()))
                .Callback<Offer, CancellationToken>((offer, _) => capturedOffer = offer)
                .ReturnsAsync((Offer offer, CancellationToken _) => offer);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be("hashed_id_123");
            capturedOffer.Should().NotBeNull();
            capturedOffer!.ImageFile.Should().Be("existing_image.png");
        }

        private CreateOfferCommand CreateValidCommand()
        {
            return new CreateOfferCommand(
                Title: "Test Offer",
                Description: "Description",
                CategoryId: 1,
                Stock: 50,
                OriginalPrice: 100m,
                DiscountedPrice: 80m,
                StartDate: DateTime.UtcNow.AddDays(1),
                EndDate: DateTime.UtcNow.AddDays(7),
                MerchantId: 10,
                ImageFileName: "default.png",
                NewImageBase64: null!
            );
        }
    }
}