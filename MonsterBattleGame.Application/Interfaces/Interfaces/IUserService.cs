using MonsterBattleGame.Application.DTOs;

namespace MonsterBattleGame.Application.Interfaces
{
    // IUserService definierar alla actions som kan göras med User
    public interface IUserService
    {
        // Hämtar alla users
        Task<List<UserDto>> GetAllAsync();

        // Hämtar en user via ID
        Task<UserDto?> GetByIdAsync(int id);

        // Skapar en ny user
        Task<UserDto> CreateAsync(UserDto dto);

        // Uppdaterar en user
        Task<bool> UpdateAsync(UserDto dto);

        // Tar bort en user via ID
        Task<bool> DeleteAsync(int id);
    }
}