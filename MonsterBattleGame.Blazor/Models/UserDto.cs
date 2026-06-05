namespace MonsterBattleGame.Blazor.Models
{
    // DTO som matchar UserDto från API:t
    public class UserDto
    {
        // User ID
        public int Id { get; set; }

        // Username
        public string Username { get; set; } = string.Empty;
    }
}