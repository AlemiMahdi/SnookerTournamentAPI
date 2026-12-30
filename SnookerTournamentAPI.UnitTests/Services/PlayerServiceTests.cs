using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.UnitTests.Services
{
    public class PlayerServiceTests
    {
        [Fact]
        public async Task GetByIdAsync_PlayerExists_ReturnsPlayer()
        {
            // Arrange
            var player = new Player
            {
                Id = 1,
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@example.com"
            };

            var repositoryMock = new Mock<IPlayerRepository>();
            repositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(player);

            var service = new PlayerService(repositoryMock.Object);

            // Act
            var result = await service.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("ronnie@example.com", result.Email);
        }

        [Fact]
        public async Task GetByIdAsync_PlayerDoesNotExist_ReturnsNull()
        {
            //Arrange
            var repositoryMock = new Mock<IPlayerRepository>();
            repositoryMock
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Player?)null);

            var service = new PlayerService(repositoryMock.Object);

            //Act
            var result = await service.GetByIdAsync(999);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_PlayersExist_ReturnsAllPlayers()
        {
            // Arrange
            var players = new List<Player>
            {
                new Player { Id = 1, FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@example.com" },
                new Player { Id = 2, FirstName = "Judd", LastName = "Trump", Email = "judd@example.com" }
            };

            var repositoryMock = new Mock<IPlayerRepository>();
            repositoryMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(players);

            var service = new PlayerService(repositoryMock.Object);

            // Act
            var result = await service.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task CreateAsync_EmailAlreadyExists_ReturnsNullAndDoesNotSave()
        {
            // Arrange
            var newPlayer = new Player
            {
                FirstName = "Test",
                LastName = "Testsson",
                Email = "ronnie@example.com"
            };

            var repositoryMock = new Mock<IPlayerRepository>();
            repositoryMock
                .Setup(r => r.EmailExistsAsync("ronnie@example.com"))
                .ReturnsAsync(true);

            var service = new PlayerService(repositoryMock.Object);

            // Act
            var result = await service.CreateAsync(newPlayer);

            // Assert
            Assert.Null(result);
            repositoryMock.Verify(r => r.AddAsync(It.IsAny<Player>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_EmailDoesNotExist_SavesAndReturnsPlayer()
        {
            //Arrange
            var newPlayer = new Player
            {
                FirstName = "Test",
                LastName = "Testsson",
                Email = "new.player@example.com"
            };

            var repositoryMock = new Mock<IPlayerRepository>();
            repositoryMock
                .Setup(r => r.EmailExistsAsync("new.player@example.com"))
                .ReturnsAsync(false);

            var service = new PlayerService(repositoryMock.Object);

            //Act
            var result = await service.CreateAsync(newPlayer);

            //Assert
            Assert.NotNull(result);
            Assert.Equal("new.player@example.com", result.Email);
            repositoryMock.Verify(r => r.AddAsync(newPlayer), Times.Once);

        }
    }
}