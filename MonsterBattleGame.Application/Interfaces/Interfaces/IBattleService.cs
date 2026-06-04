using MonsterBattleGame.Application.DTOs;
using MonsterBattleGame.Domain.Enums;

namespace MonsterBattleGame.Application.Interfaces
{
    // IBattleService definierar alla actions för battles
    public interface IBattleService
    {
        // Startar en ny battle
        Task<BattleDto> StartBattleAsync(int userId, MonsterType playerMonster);

        // Hämtar alla battles för en specifik user
        Task<List<BattleDto>> GetBattleHistoryAsync(int userId);
    }
}