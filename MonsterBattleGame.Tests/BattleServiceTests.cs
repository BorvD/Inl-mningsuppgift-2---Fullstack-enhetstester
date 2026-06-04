using NSubstitute;
using MonsterBattleGame.Application.Services;
using MonsterBattleGame.Domain.Interfaces;
using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Domain.Enums;
using Xunit;

namespace MonsterBattleGame.Tests
{
    public class BattleServiceTests
    {
        private readonly IBattleRepository _repo;
        private readonly BattleService _service;

        public BattleServiceTests()
        {
            // ARRANGE (gemensam setup)
            // Skapar fake repository med NSubstitute
            _repo = Substitute.For<IBattleRepository>();

            // Skapar service vi testar
            _service = new BattleService(_repo);
        }

        [Fact]
        public async Task StartBattleAsync_ShouldCreateAndSaveBattle_WhenCalled()
        {
            // ARRANGE
            // Repository ska acceptera att spara battle
            _repo.When(x => x.AddAsync(Arg.Any<Battle>()))
                  .Do(_ => { });

            // ACT
            var result = await _service.StartBattleAsync(1, MonsterType.Fire);

            // ASSERT
            // Kontrollerar att ett resultat returneras
            Assert.NotNull(result);

            // Kontrollerar att userId skickas korrekt vidare
            Assert.Equal(1, result.UserId);

            // Kontrollerar att repository faktiskt användes
            await _repo.Received(1).AddAsync(Arg.Any<Battle>());
        }

        [Fact]
        public async Task GetBattleHistoryAsync_ShouldReturnEmptyList_WhenNoBattlesExist()
        {
            // ARRANGE
            // Simulerar tom databas
            _repo.GetAllAsync().Returns(new List<Battle>());

            // ACT
            var result = await _service.GetBattleHistoryAsync(1);

            // ASSERT
            // Ska inte krascha och returnera tom lista
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetBattleHistoryAsync_ShouldOnlyReturnBattles_ForSpecificUser()
        {
            // ARRANGE
            // Vi simulerar battles från flera users
            _repo.GetAllAsync().Returns(new List<Battle>
            {
                new Battle { Id = 1, UserId = 1, Winner = "Player" },
                new Battle { Id = 2, UserId = 2, Winner = "Enemy" },
                new Battle { Id = 3, UserId = 1, Winner = "Draw" }
            });

            // ACT
            var result = await _service.GetBattleHistoryAsync(1);

            // ASSERT
            // Ska bara returnera battles för userId = 1
            Assert.Equal(2, result.Count);

            // Extra kontroll för korrekt filtrering
            Assert.All(result, b => Assert.Equal(1, b.UserId));
        }
    }
}
