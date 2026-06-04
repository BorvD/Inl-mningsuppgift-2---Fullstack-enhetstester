using MonsterBattleGame.Application.DTOs;
using MonsterBattleGame.Application.Services;
using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Domain.Interfaces;
using NSubstitute;
using Xunit;

namespace MonsterBattleGame.Tests
{
    public class UserServiceTests
    {
        [Fact]
        public async Task GetAllAsync_ShouldReturnUsers_WhenUsersExist()
        {
            // ARRANGE
            // Skapar en fake repository som vi kan styra själv
            var repo = Substitute.For<IUserRepository>();

            // Vi bestämmer vad repository ska returnera
            repo.GetAllAsync().Returns(new List<User>
            {
                new User { Id = 1, Username = "Borv" },
                new User { Id = 2, Username = "TestUser" }
            });

            // Skapar service med fake repository
            var service = new UserService(repo);

            // ACT
            // Kör metoden vi vill testa
            var result = await service.GetAllAsync();

            // ASSERT
            // Kontrollerar att vi fick tillbaka rätt data
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Borv", result[0].Username);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnUser_WhenUserExists()
        {
            // ARRANGE
            // Skapar en fake repository som vi kan styra själv
            var repo = Substitute.For<IUserRepository>();

            // Vi bestämmer att repository returnerar en user
            repo.GetByIdAsync(1).Returns(new User
            {
                Id = 1,
                Username = "Borv"
            });

            // Skapar service med fake repository
            var service = new UserService(repo);

            // ACT
            // Hämtar user via id
            var result = await service.GetByIdAsync(1);

            // ASSERT
            // Kontrollerar att rätt user returneras
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Borv", result.Username);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
        {
            // ARRANGE
            // Skapar en fake repository som vi kan styra själv
            var repo = Substitute.For<IUserRepository>();

            // Vi simulerar att user inte finns
            repo.GetByIdAsync(99).Returns((User?)null);

            // Skapar service med fake repository
            var service = new UserService(repo);

            // ACT
            // Försöker hämta user som inte finns
            var result = await service.GetByIdAsync(99);

            // ASSERT
            // Kontrollerar att vi får null tillbaka
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnCreatedUser_WithId()
        {
            // ARRANGE
            // Skapar en fake repository som vi kan styra själv
            var repo = Substitute.For<IUserRepository>();

            // Vi simulerar att databasen sätter Id efter att användaren sparas
            repo.When(x => x.AddAsync(Arg.Any<User>()))
                .Do(callInfo =>
                {
                    var user = callInfo.Arg<User>();
                    user.Id = 1;
                });

            // Skapar service med fake repository
            var service = new UserService(repo);

            var dto = new UserDto
            {
                Username = "Borv"
            };

            // ACT
            // Skapar ny user
            var result = await service.CreateAsync(dto);

            // ASSERT
            // Kontrollerar att user skapades korrekt
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Borv", result.Username);
        }
    }
}