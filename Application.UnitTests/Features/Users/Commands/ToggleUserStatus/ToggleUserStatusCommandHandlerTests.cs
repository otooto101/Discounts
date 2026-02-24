using Application.Features.Users.Commands.ToggleUserStatus;
using Application.Interfaces;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Users.Commands.ToggleUserStatus
{
    public class ToggleUserStatusCommandHandlerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly ToggleUserStatusCommandHandler _handler;

        public ToggleUserStatusCommandHandlerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _handler = new ToggleUserStatusCommandHandler(_authServiceMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldCallToggleUserStatusAsync_WithCorrectId()
        {
            // Arrange
            var identityId = "test-identity-123";
            var command = new ToggleUserStatusCommand(identityId);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert - This is the core of the handler test
            _authServiceMock.Verify(x => x.ToggleUserStatusAsync(identityId), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldNotSuppressExceptions_FromAuthService()
        {
            // Arrange
            var command = new ToggleUserStatusCommand("any-id");
            _authServiceMock
                .Setup(x => x.ToggleUserStatusAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Infrastructure Failure"));

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert - Ensuring the handler doesn't swallow errors
            await act.Should().ThrowAsync<Exception>().WithMessage("Infrastructure Failure");
        }
    }
}