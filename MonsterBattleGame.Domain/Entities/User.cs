namespace MonsterBattleGame.Domain.Entities
{
    // User representerar en spelare i systemet
    public class User
    {
        // Unikt ID för databasen
        public int Id { get; set; }

        // Spelarens användarnamn
        public string Username { get; set; } = string.Empty;

        // En användare kan ha många battles
        public List<Battle> Battles { get; set; } = new();
    }
}