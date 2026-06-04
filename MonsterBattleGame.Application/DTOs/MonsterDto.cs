using MonsterBattleGame.Domain.Enums;

namespace MonsterBattleGame.Application.DTOs
{
    // DTO används för att skicka data mellan API och frontend
    public class MonsterDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public MonsterType Type { get; set; }

        public int MaxHealth { get; set; }
        public int CurrentHealth { get; set; }

        public int AttackPower { get; set; }
    }
}