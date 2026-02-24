using Application.Common.Dtos;
using Application.Common.Models;
using Application.Features.Admin.Queries.GetAdminDashboard;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Specifications.Offers;
using FluentAssertions;
using Moq;
using Application.Features.Admin.Queries.GetAdminDashboard;

namespace Application.UnitTests.Features.Admin.Queries.GetAdminDashboard
{
    public class GetAdminDashboardQueryHandlerTests
    {
        private readonly Mock<IOfferRepository> _offerRepoMock;
        private readonly Mock<IParallelTaskRunner> _parallelRunnerMock;
        private readonly GetAdminDashboardQueryHandler _handler;

        public GetAdminDashboardQueryHandlerTests()
        {
            _offerRepoMock = new Mock<IOfferRepository>();
            _parallelRunnerMock = new Mock<IParallelTaskRunner>();

            _handler = new GetAdminDashboardQueryHandler(_offerRepoMock.Object, _parallelRunnerMock.Object);
        }

        #region Happy Path

        [Fact]
        public async Task Handle_ValidRequest_ShouldRunInParallelAndMapToDto()
        {
            // Arrange
            var query = new GetAdminDashboardQuery();
            var ct = CancellationToken.None;

            var expectedCounts = new OfferCounts();
            // Set properties on expectedCounts based on actual model (e.g., expectedCounts.Active = 10)
            _parallelRunnerMock
                .Setup(x => x.RunAsync(It.IsAny<Func<IOfferRepository, Task<OfferCounts>>>(), ct))
                .ReturnsAsync(expectedCounts);

            var expectedUserStats = new UserStatisticsDto();
            _parallelRunnerMock
                .Setup(x => x.RunAsync(It.IsAny<Func<IUserRepository, Task<UserStatisticsDto>>>(), ct))
                .ReturnsAsync(expectedUserStats);

            var expectedOffers = new List<Offer>
            {
                new Offer("Recent Offer 1", "Desc", 100m, 50m, 10, DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(5), 1, 1)
            };

            _offerRepoMock
                .Setup(x => x.ListAsync(It.IsAny<GetRecentOffersSpec>(), ct))
                .ReturnsAsync(expectedOffers);

            // Act
            var result = await _handler.Handle(query, ct);

            // Assert
            result.Should().NotBeNull();

            // Mapster handles the mapping, we verify the collections are mapped
            result.RecentOffers.Should().NotBeNull();
            result.RecentOffers.Should().HaveCount(1);

            // Ensure parallel tasks were actually invoked
            _parallelRunnerMock.Verify(x => x.RunAsync(It.IsAny<Func<IOfferRepository, Task<OfferCounts>>>(), ct), Times.Once);
            _parallelRunnerMock.Verify(x => x.RunAsync(It.IsAny<Func<IUserRepository, Task<UserStatisticsDto>>>(), ct), Times.Once);
            _offerRepoMock.Verify(x => x.ListAsync(It.IsAny<GetRecentOffersSpec>(), ct), Times.Once);
        }

        #endregion

        #region Async State Machine Exception Branches

        [Fact]
        public async Task Handle_WhenRecentOffersCallFails_ShouldThrowImmediately()
        {
            // Arrange
            var query = new GetAdminDashboardQuery();
            var ct = CancellationToken.None;

            // Parallel tasks succeed
            _parallelRunnerMock
                .Setup(x => x.RunAsync(It.IsAny<Func<IOfferRepository, Task<OfferCounts>>>(), ct))
                .ReturnsAsync(new OfferCounts());
            _parallelRunnerMock
                .Setup(x => x.RunAsync(It.IsAny<Func<IUserRepository, Task<UserStatisticsDto>>>(), ct))
                .ReturnsAsync(new UserStatisticsDto());

            // Synchronous await fails
            var expectedException = new Exception("Database timeout");
            _offerRepoMock
                .Setup(x => x.ListAsync(It.IsAny<GetRecentOffersSpec>(), ct))
                .ThrowsAsync(expectedException);

            // Act
            Func<Task> act = () => _handler.Handle(query, ct);

            // Assert
            await act.Should().ThrowAsync<Exception>().WithMessage("Database timeout");
        }

        [Fact]
        public async Task Handle_WhenParallelTaskFails_ShouldBubbleUpExceptionDuringWhenAll()
        {
            // Arrange
            var query = new GetAdminDashboardQuery();
            var ct = CancellationToken.None;

            var expectedException = new InvalidOperationException("User Service Offline");

            // OfferCounts succeeds
            _parallelRunnerMock
                .Setup(x => x.RunAsync(It.IsAny<Func<IOfferRepository, Task<OfferCounts>>>(), ct))
                .ReturnsAsync(new OfferCounts());

            // UserStats fails - simulate a faulted task
            _parallelRunnerMock
                .Setup(x => x.RunAsync(It.IsAny<Func<IUserRepository, Task<UserStatisticsDto>>>(), ct))
                .Returns(Task.FromException<UserStatisticsDto>(expectedException));

            // Recent offers succeeds
            _offerRepoMock
                .Setup(x => x.ListAsync(It.IsAny<GetRecentOffersSpec>(), ct))
                .ReturnsAsync(new List<Offer>());

            // Act
            Func<Task> act = () => _handler.Handle(query, ct);

            // Task.WhenAll should unpack the AggregateException and throw the inner InvalidOperationException
            await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("User Service Offline");
        }

        #endregion
    }
}