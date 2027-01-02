using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.UnitTests.Services
{
    public class TournamentServiceTests
    {
        private readonly Mock<ITournamentRepository> _tournamentRepositoryMock = new();
        private readonly Mock<IPlayerRepository> _playerRepositoryMock = new();
        private readonly TournamentService _service;

        public TournamentServiceTests()
        {
            _service = new TournamentService(
                _tournamentRepositoryMock.Object,
                _playerRepositoryMock.Object);
        }

        [Fact]
        public async Task RegisterPlayerAsync_PlayerAlreadyRegistered_ReturnsAlreadyRegisteredAndDoesNotSave()
        {
            // Arrange
            _tournamentRepositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Tournament { Id = 1, Name = "Test Open" });

            _playerRepositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Player { Id = 1, FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@example.com" });

            _tournamentRepositoryMock
                .Setup(r => r.IsPlayerRegisteredAsync(1, 1))
                .ReturnsAsync(true);

            // Act
            var result = await _service.RegisterPlayerAsync(1, 1);

            // Assert
            Assert.Equal(RegistrationResult.AlreadyRegistered, result);
            _tournamentRepositoryMock.Verify(
                r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()),
                Times.Never);
        }
    }
}