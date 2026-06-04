using MonsterBattleGame.Application.DTOs;

namespace MonsterBattleGame.Application.Interfaces
{
    // IMonsterService definierar ALLA actions som kan göras med Monster
    // Detta är ett kontrakt som MonsterService måste följa
    public interface IMonsterService
    {
        // Hämtar alla monsters från systemet
        Task<List<MonsterDto>> GetAllAsync();

        // Hämtar ett specifikt monster via ID
        Task<MonsterDto?> GetByIdAsync(int id);

        // Skapar ett nytt monster i systemet
        Task<MonsterDto> CreateAsync(MonsterDto dto);

        // Uppdaterar ett befintligt monster
        // Returnerar true om uppdatering lyckades, annars false
        Task<bool> UpdateAsync(MonsterDto dto);

        // Tar bort ett monster via ID
        // Returnerar true om borttagning lyckades
        Task<bool> DeleteAsync(int id);
    }
}