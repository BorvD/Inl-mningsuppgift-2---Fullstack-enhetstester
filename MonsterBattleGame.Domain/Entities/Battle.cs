namespace MonsterBattleGame.Domain.Entities
{
    // Battle representerar en strid mellan en användare och ett monster
    public class Battle
    {
        // Unikt ID för databasen
        public int Id { get; set; }

        // Foreign Key till User-tabellen
        public int UserId { get; set; }

        // Navigation property till användaren
        public User User { get; set; } = null!;

        // Namnet på vinnaren av striden
        public string Winner { get; set; } = string.Empty;

        // Datum då striden spelades
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}