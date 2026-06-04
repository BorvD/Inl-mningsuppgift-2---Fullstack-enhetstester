using MonsterBattleGame.Domain.Enums;

namespace MonsterBattleGame.Domain.Entities
{
    // Monster representerar ett monster som kan användas i battles
    public class Monster
    {
        // Unikt ID för databasen
        public int Id { get; set; }

        // Monstrets namn
        public string Name { get; set; } = string.Empty;

        // Vilken typ monstret är
        // Fire, Water eller Grass
        public MonsterType Type { get; set; }

        // Hur mycket hälsa monstret har från början
        public int MaxHealth { get; set; }

        //Hur mycket liv montret har nu
        public int CurrentHealth { get; set; }

        // Hur mycket skada monstret gör
        public int AttackPower { get; set; }
    }
}