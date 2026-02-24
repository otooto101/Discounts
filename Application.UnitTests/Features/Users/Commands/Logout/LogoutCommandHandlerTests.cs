using Application.Features.Users.Commands.Logout;
using Application.Interfaces;
using FluentAssertions;
using Moq;

namespace Application.UnitTests.Features.Users.Commands.Logout
{
    public class LogoutCommandHandlerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly LogoutCommandHandler _handler;

        public LogoutCommandHandlerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _handler = new LogoutCommandHandler(_authServiceMock.Object);
        }

        [Fact]
        public async Task Handle_ValidRequest_ShouldInvokeLogoutOnAuthService()
        {
            // Arrange
            var command = new LogoutCommand();

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _authServiceMock.Verify(x => x.LogoutAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_WhenCalled_ShouldReturnCompletedTask()
        {
            // Arrange
            var command = new LogoutCommand();
            _authServiceMock.Setup(x => x.LogoutAsync()).Returns(Task.CompletedTask);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().NotThrowAsync();
            _authServiceMock.Verify(x => x.LogoutAsync(), Times.Once);
        }
    }
}