namespace MonsterBattleGame.Blazor.Models
{
    // DTO som matchar backend
    public class BattleDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string PlayerMonster { get; set; } = string.Empty;
        public string EnemyMonster { get; set; } = string.Empty;
        public string Winner { get; set; } = string.Empty;
    }
}