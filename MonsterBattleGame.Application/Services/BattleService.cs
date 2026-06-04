using MonsterBattleGame.Application.DTOs;
using MonsterBattleGame.Application.Interfaces;
using MonsterBattleGame.Domain.Entities;
using MonsterBattleGame.Domain.Enums;
using MonsterBattleGame.Domain.Interfaces;

namespace MonsterBattleGame.Application.Services
{
    // BattleService hanterar all logik för strider i spelet
    public class BattleService : IBattleService
    {
        // Repository används för att spara battles i databasen
        private readonly IBattleRepository _battleRepository;

        // Dependency Injection (repository skickas in via Program.cs)
        public BattleService(IBattleRepository battleRepository)
        {
            _battleRepository = battleRepository;
        }

        // Startar en ny battle mellan spelaren och en slumpad fiende
        public async Task<BattleDto> StartBattleAsync(int userId, MonsterType playerMonster)
        {
            // Slumpar fram fiendens monster
            var values = Enum.GetValues(typeof(MonsterType));
            var enemy = (MonsterType)values.GetValue(new Random().Next(values.Length))!;

            // Enkel vinnare-logik
            var winner =
                playerMonster == enemy ? "Draw" :
                playerMonster == MonsterType.Fire && enemy == MonsterType.Grass ? "Player" :
                playerMonster == MonsterType.Water && enemy == MonsterType.Fire ? "Player" :
                playerMonster == MonsterType.Grass && enemy == MonsterType.Water ? "Player" :
                "Enemy";

            // Skapar battle (MATCHAR DIN ENTITY exakt)
            var battle = new Battle
            {
                UserId = userId,
                Winner = winner,
                CreatedAt = DateTime.UtcNow
            };

            // Spara i databasen
            await _battleRepository.AddAsync(battle);

            // Returnera till frontend
            return new BattleDto
            {
                Id = battle.Id,
                UserId = userId,
                PlayerMonster = playerMonster.ToString(),
                EnemyMonster = enemy.ToString(),
                Winner = winner
            };


        }
        // Hämtar alla battles för en specifik user
        public async Task<List<BattleDto>> GetBattleHistoryAsync(int userId)
        {
            // Hämtar alla battles från databasen
            var battles = await _battleRepository.GetAllAsync();

            // Filtrerar på userId och mappar till DTO
            return battles
                .Where(b => b.UserId == userId)
                .Select(b => new BattleDto
                {
                    Id = b.Id,
                    UserId = b.UserId,
                    PlayerMonster = "Unknown", // vi sparar inte detta i entity just nu
                    EnemyMonster = "Unknown",  // samma här
                    Winner = b.Winner
                })
                .ToList();
        }
    }
}