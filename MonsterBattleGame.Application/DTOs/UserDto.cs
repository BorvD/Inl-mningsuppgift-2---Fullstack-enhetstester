namespace MonsterBattleGame.Application.DTOs
{
    // DTO används för att skicka data mellan API och frontend
    public class UserDto
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;
    }
}