using MonsterBattleGame.Domain.Entities;

namespace MonsterBattleGame.Domain.Interfaces
{
    // Repository för User-entiteten
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<bool> ExistsAsync(int id);
    }
}