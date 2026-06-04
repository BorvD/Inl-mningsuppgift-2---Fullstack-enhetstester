using NSubstitute;
using MonsterBattleGame.Application.Services;
using MonsterBattleGame.Domain.Interfaces;
using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Application.DTOs;
using MonsterBattleGame.Domain.Enums;
using Xunit;

namespace MonsterBattleGame.Tests
{
    public class MonsterServiceTests
    {
        private readonly IMonsterRepository _repo;
        private readonly MonsterService _service;

        public MonsterServiceTests()
        {
            // ARRANGE (gemensam setup för alla tester i klassen)
            // Skapar en fake repository som vi kan styra i testerna
            _repo = Substitute.For<IMonsterRepository>();

            // Skapar service med fake repository (DI)
            _service = new MonsterService(_repo);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnMonsters()
        {
            // ARRANGE
            // Vi simulerar att databasen har två monsters
            _repo.GetAllAsync().Returns(new List<Monster>
            {
                new Monster
                {
                    Id = 1,
                    Name = "Fire Dragon",
                    Type = MonsterType.Fire,
                    MaxHealth = 100,
                    CurrentHealth = 100,
                    AttackPower = 20
                },
                new Monster
                {
                    Id = 2,
                    Name = "Water Serpent",
                    Type = MonsterType.Water,
                    MaxHealth = 90,
                    CurrentHealth = 90,
                    AttackPower = 15
                }
            });

            // ACT
            // Anropar service-metoden vi vill testa
            var result = await _service.GetAllAsync();

            // ASSERT
            // Kontrollerar att rätt antal returneras
            Assert.Equal(2, result.Count);
            Assert.Equal("Fire Dragon", result[0].Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnMonster_WhenExists()
        {
            // ARRANGE
            // Vi simulerar att ett monster finns i databasen
            _repo.GetByIdAsync(1).Returns(new Monster
            {
                Id = 1,
                Name = "Grass Golem",
                Type = MonsterType.Grass,
                MaxHealth = 120,
                CurrentHealth = 110,
                AttackPower = 18
            });

            // ACT
            var result = await _service.GetByIdAsync(1);

            // ASSERT
            // Kontrollerar att rätt monster returneras
            Assert.NotNull(result);
            Assert.Equal(1, result!.Id);
            Assert.Equal("Grass Golem", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenMonsterDoesNotExist()
        {
            // ARRANGE
            // Vi simulerar att inget monster finns
            _repo.GetByIdAsync(99).Returns((Monster?)null);

            // ACT
            var result = await _service.GetByIdAsync(99);

            // ASSERT
            // Förväntar oss null eftersom monster inte finns
            Assert.Null(result);
        }
    }
}