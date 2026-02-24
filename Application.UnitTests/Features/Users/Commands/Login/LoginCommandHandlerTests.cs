using Application.Features.Users.Commands.Login;
using Application.Interfaces;
using Domain.Constants;
using Domain.Enums;
using FluentAssertions;
using Moq;
using System.Security.Authentication;

namespace Application.UnitTests.Features.Users.Commands.Login
{
    public class LoginCommandHandlerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly LoginCommandHandler _handler;

        public LoginCommandHandlerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _handler = new LoginCommandHandler(_authServiceMock.Object);
        }

        #region Logic Coverage: Success Path

        [Theory]
        [InlineData(UserRole.Admin)]
        [InlineData(UserRole.Merchant)]
        [InlineData(UserRole.Customer)]
        public async Task Handle_ValidCredentials_ShouldReturnUserRole(UserRole expectedRole)
        {
            // Arrange
            var command = new LoginCommand("oto@example.com", "SecurePass123!", true);

            _authServiceMock
                .Setup(x => x.LoginAsync(command.Email, command.Password, command.RememberMe))
                .ReturnsAsync(expectedRole);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedRole);
            _authServiceMock.Verify(x => x.LoginAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region Logic Coverage: Failure Path

        [Fact]
        public async Task Handle_InvalidCredentials_ShouldThrowAuthenticationException()
        {
            // Arrange
            var command = new LoginCommand("wrong@example.com", "WrongPass", false);

            _authServiceMock
                .Setup(x => x.LoginAsync(command.Email, command.Password, command.RememberMe))
                .ReturnsAsync((UserRole?)null);

            // Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<AuthenticationException>()
                .WithMessage(DomainErrors.Auth.InvalidCredentials);

            _authServiceMock.Verify(x => x.LoginAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion
    }
}